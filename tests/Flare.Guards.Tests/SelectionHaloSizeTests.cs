using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Flare.Abstractions;

namespace Flare.Guards.Tests;

/// <summary>
/// The selection halo is painted as a control-sized disc plus a box-shadow spread of
/// <c>(StateLayerSize - size) / 2</c>. That arithmetic is only valid while the halo is at least as
/// large as the control: a smaller halo makes the spread negative, the outer shadow is clipped
/// inside the border box, and the visible halo silently becomes the box itself instead of the
/// configured circle. Core cannot correct a theme at runtime, so the relationship is a theme
/// contract and this guard holds it for every in-box theme, including a theme package added later.
/// </summary>
public sealed class SelectionHaloSizeTests
{
    // rem and px are the absolute units the in-box themes use for these tokens. A var() or calc()
    // would have to be resolved against a rendered document; the guard reports it as unsupported
    // instead of going quiet.
    private static readonly Regex LengthPattern =
        new(@"^(?<value>\d+(?:\.\d+)?)(?<unit>rem|px)$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    // 1rem = 16px is the CSS initial page font size; the ratio is what makes the two units comparable.
    private const double PxPerRem = 16;

    public static IEnumerable<object[]> Themes() =>
        ThemeInstances().Select(t => new object[] { t.Id });

    [Theory]
    [MemberData(nameof(Themes))]
    public void CheckboxHalo_IsNeverSmallerThanTheBox(string themeId)
    {
        var checkbox = ThemeInstances().Single(t => t.Id == themeId).Design.Checkbox;

        AssertHaloCoversEveryStep(themeId, "checkbox", checkbox.StateLayerSize,
        [
            ("Xs", checkbox.SizeXs),
            ("Sm", checkbox.SizeSm),
            ("Md", checkbox.SizeMd),
            ("Lg", checkbox.SizeLg),
            ("Xl", checkbox.SizeXl),
        ]);
    }

    [Theory]
    [MemberData(nameof(Themes))]
    public void RadioHalo_IsNeverSmallerThanTheRing(string themeId)
    {
        var radio = ThemeInstances().Single(t => t.Id == themeId).Design.Radio;

        AssertHaloCoversEveryStep(themeId, "radio", radio.StateLayerSize,
        [
            ("Xs", radio.SizeXs),
            ("Sm", radio.SizeSm),
            ("Md", radio.SizeMd),
            ("Lg", radio.SizeLg),
            ("Xl", radio.SizeXl),
        ]);
    }

    private static void AssertHaloCoversEveryStep(
        string themeId, string control, string halo, (string Name, string Value)[] steps)
    {
        var haloPx = LengthPx(themeId, control, "StateLayerSize", halo);

        foreach (var (name, value) in steps)
        {
            var stepPx = LengthPx(themeId, control, name, value);
            Assert.True(haloPx >= stepPx,
                $"Theme '{themeId}' gives the {control} a {value} {name} size but a {halo} halo. Core "
                + "paints the halo as the control plus a box-shadow spread of (StateLayerSize - size) / 2: "
                + "a negative spread is clipped inside the control, so the halo would silently become the "
                + "control-sized disc instead of the configured circle. Make StateLayerSize at least as "
                + "large as every size step.");
        }
    }

    private static double LengthPx(string themeId, string control, string token, string value)
    {
        var match = LengthPattern.Match(value.Trim());
        Assert.True(match.Success,
            $"Theme '{themeId}' gives {control} {token} = \"{value}\", which this guard cannot compare. "
            + "The size ramp and StateLayerSize must be absolute rem or px lengths.");

        var number = double.Parse(match.Groups["value"].Value, CultureInfo.InvariantCulture);
        return match.Groups["unit"].Value == "rem" ? number * PxPerRem : number;
    }

    private static List<ITheme> ThemeInstances()
    {
        // Touch one type per theme package so the assembly is loaded before it is reflected over.
        _ = new[]
        {
            typeof(Flare.Theme.Aero.AeroTheme),
            typeof(Flare.Theme.FluentUI2.FluentUI2Theme),
            typeof(Flare.Theme.LiquidGlass.LiquidGlassTheme),
            typeof(Flare.Theme.MaterialDesign2.MaterialDesign2Theme),
            typeof(Flare.Theme.MaterialDesign3.MaterialDesign3Theme),
            typeof(Flare.Theme.MaterialDesign3Expressive.MaterialDesign3ExpressiveTheme),
            typeof(Flare.Theme.VisualStudio.VisualStudioTheme),
        };

        return AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.GetName().Name?.StartsWith("Flare.Theme.", StringComparison.Ordinal) == true)
            .SelectMany(SafeTypes)
            .Where(t => t is { IsAbstract: false, IsInterface: false }
                && typeof(ITheme).IsAssignableFrom(t)
                && t.GetConstructor(Type.EmptyTypes) is not null)
            .Select(t => (ITheme)Activator.CreateInstance(t)!)
            .GroupBy(t => t.Id, StringComparer.Ordinal)
            .Select(g => g.First())
            .OrderBy(t => t.Id, StringComparer.Ordinal)
            .ToList();
    }

    private static IEnumerable<Type> SafeTypes(Assembly a)
    {
        try { return a.GetTypes(); }
        catch (ReflectionTypeLoadException e) { return e.Types.Where(t => t is not null)!; }
    }
}
