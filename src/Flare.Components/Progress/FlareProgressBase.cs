using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace Flare.Components;

/// <summary>
/// Carries what a linear and a circular progress indicator genuinely share: the value they report,
/// the step they take on the size scale, and the color role they paint in. Everything past that -
/// the track, the arc, the buffer, the zones, the ring geometry - differs between the two, which is
/// why they are separate components rather than one with a variant switch.
/// </summary>
public abstract class FlareProgressBase : FlareComponentBase, IFlareSized
{
    /// <summary>Percentage value (0-100); null for indeterminate mode. A non-finite value
    /// (<see cref="double.NaN"/>, positive or negative infinity) is treated as not given, so ARIA and
    /// the geometry agree on an indeterminate indicator instead of emitting NaN.</summary>
    [Parameter] public double? Value { get; set; }

    /// <summary>
    /// Size step on the shared <see cref="FlareSize"/> scale, the same one <see cref="FlareSlider"/>
    /// and <see cref="FlareMeter"/> use. It selects which per-size theme token the CSS reads and
    /// carries no geometry of its own, so the theme owns what each step is worth. When the caller does
    /// not supply it, the nearest <see cref="FlareSizeScope"/> supplies the step.
    /// </summary>
    [Parameter] public FlareSize Size { get; set; } = FlareSize.Md;

    [CascadingParameter] private IFlareSizeContext? SizeContext { get; set; }

    private FlareSize EffectiveSize => ResolveSize(Size, SizeContext);

    /// <summary>Semantic color applied to the progress indicator.</summary>
    [Parameter] public FlareColor Color { get; set; } = FlareColor.Default;

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.Progress.Root;

    private protected static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

    /// <summary>True when no usable value was given and the indicator reports only that work is happening.
    /// Non-finite numbers are not a percentage, so they count as "not given".</summary>
    private protected bool Indeterminate => Value is not { } value || !IsFinite(value);

    /// <summary>The value held to 0-100, so an out-of-range one cannot overflow the track. Math.Clamp
    /// alone propagates NaN, which is why the finite check comes first.</summary>
    private protected double ClampedValue =>
        Value is { } value && IsFinite(value) ? Math.Clamp(value, 0, 100) : 0;

    /// <summary>The value as ARIA wants it, or null while indeterminate.</summary>
    private protected string? AriaValueNow =>
        Indeterminate ? null : ClampedValue.ToString("F0", CultureInfo.InvariantCulture);

    /// <summary>Role colors arrive as a shared class that sets <c>--fc-main</c>.</summary>
    private protected string ColorClass => Color.CssClass ?? string.Empty;

    /// <summary>A custom color has no class, so it sets the same token inline instead.</summary>
    private protected string ColorTokens =>
        Color.IsCustom ? $"{Css.Tokens.LocalColor.Main}:{Color.Value};" : string.Empty;

    /// <summary>The size class only selects a theme token; it carries no measurement itself.</summary>
    private protected string SizeClass => EffectiveSize switch
    {
        FlareSize.Sm => Css.Classes.Progress.SizeSm,
        FlareSize.Md => Css.Classes.Progress.SizeMd,
        FlareSize.Lg => Css.Classes.Progress.SizeLg,
        FlareSize.Xl => Css.Classes.Progress.SizeXl,
        _ => Css.Classes.Progress.SizeXs,
    };
}
