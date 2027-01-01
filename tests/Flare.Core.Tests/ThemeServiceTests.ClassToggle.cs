using Flare.Abstractions;
using Flare.Theming;
using Flare.Abstractions.Tokens;
using Flare.Theme.MaterialDesign3.Tokens;

namespace Flare.Core.Tests;

// Defaults, class toggle, injection and palette switch tests for the theme service.
public partial class ThemeServiceTests
{
    [Fact]
    public void Constructor_SetsDefaults()
    {
        var s = Make(out _);
        Assert.Equal("t1", s.CurrentTheme.Id);
        Assert.Equal("p1", s.CurrentPalette.Id);
        Assert.Equal(ThemeMode.Light, s.Mode);
        Assert.False(s.IsDark);
        Assert.Equal(ThemeDelivery.ClassToggle, s.Delivery);
    }

    [Fact]
    public async Task ClassToggle_StaticBundle_ContainsActiveThemeAndPalette()
    {
        var s = Make(out var inj);
        s.RegisterPalette(Pal("p2", light: "#222222"));
        await s.EnsureStaticCssAsync();

        // Only the active theme/palette are emitted up front -- not every registered palette.
        Assert.Contains(".flare-theme-t1{", inj.LastStaticCss);
        Assert.Contains(".flare-palette-p1{", inj.LastStaticCss);
        Assert.DoesNotContain(".flare-palette-p2{", inj.LastStaticCss);
    }

    [Fact]
    public async Task ClassToggle_ReusesBundleForModeAndRefreshesDesignExplicitly()
    {
        var injector = new FakeInjector();
        var theme = new FakeTheme("t1");
        var service = new ThemeService(injector, theme, Pal("p1"));
        await service.EnsureStaticCssAsync();
        var reads = theme.DesignReads;
        var css = injector.LastStaticCss;

        await service.SetModeAsync(ThemeMode.Dark);
        await service.SetRtlAsync(true);
        Assert.Equal(reads, theme.DesignReads);
        Assert.Same(css, injector.LastStaticCss);

        theme.Design = Design() with { FocusRing = "1px solid #123456" };
        await service.EnsureStaticCssAsync();
        Assert.True(theme.DesignReads > reads);
        Assert.Contains("1px solid #123456", injector.LastStaticCss);
    }

    [Fact]
    public async Task ClassToggle_RequireThemeAssets_AddsNonActivePaletteToBundle()
    {
        var s = Make(out var inj);
        s.RegisterPalette(Pal("p2", light: "#222222"));
        await s.EnsureStaticCssAsync();
        Assert.DoesNotContain(".flare-palette-p2{", inj.LastStaticCss);

        // A FlareThemeScope requesting p2 makes its class rules available without switching.
        await s.RequireThemeAssetsAsync(null, "p2");

        Assert.Contains(".flare-palette-p1{", inj.LastStaticCss);   // active stays
        Assert.Contains(".flare-palette-p2{", inj.LastStaticCss);
        Assert.Contains($"{Css.Tokens.Color.Primary}:#222222;", inj.LastStaticCss);
    }

    [Fact]
    public async Task ClassToggle_SetPalette_SwitchesWithoutVarInjection()
    {
        var s = Make(out var inj);
        s.RegisterPalette(Pal("p2", light: "#222222"));
        await s.SetPaletteAsync("p2");

        Assert.Equal("p2", s.CurrentPalette.Id);
        Assert.Equal(0, inj.InjectCount);            // no full var injection
        Assert.NotNull(inj.LastStaticCss);            // static bundle applied
    }

    [Fact]
    public async Task Inject_SetPalette_InjectsLightColors()
    {
        var s = Make(out var inj, ThemeDelivery.Inject);
        s.RegisterPalette(Pal("p2", light: "#222222"));
        await s.SetPaletteAsync("p2");

        Assert.Equal("#222222", inj.LastColors!.Primary);
    }

    [Fact]
    public async Task Inject_SetMode_Dark_InjectsDarkColors()
    {
        var s = Make(out var inj, ThemeDelivery.Inject);
        await s.SetModeAsync(ThemeMode.Dark);

        Assert.True(s.IsDark);
        Assert.Equal("#EEEEEE", inj.LastColors!.Primary);
    }

    [Fact]
    public async Task AutoMode_FollowsSystemDark()
    {
        var s = Make(out _);
        await s.SetModeAsync(ThemeMode.Auto);
        Assert.False(s.IsDark);

        await s.SetSystemDarkAsync(true);
        Assert.True(s.IsDark);
    }

    [Fact]
    public async Task SetTheme_SwitchesAndFiresEvent()
    {
        var s = Make(out _);
        s.RegisterTheme(new FakeTheme("t2"));
        var fired = false;
        s.OnThemeChanged += () => { fired = true; return Task.CompletedTask; };

        await s.SetThemeAsync("t2");

        Assert.Equal("t2", s.CurrentTheme.Id);
        Assert.True(fired);
    }

    [Fact]
    public async Task SetTheme_ThrowsForUnregistered()
    {
        var s = Make(out _);
        await Assert.ThrowsAsync<InvalidOperationException>(() => s.SetThemeAsync("nope"));
    }

    [Fact]
    public void GeneratePalette_UsesDefaultGenerator_WhenThemeHasNone()
    {
        var s = Make(out _);
        var p = s.GeneratePalette("g", "G", new PaletteSeed("#2B579A"));
        Assert.Equal("#2B579A", p.Light.Primary); // default generator keeps the seed as primary
    }

    [Fact]
    public async Task GeneratePalette_UsesCurrentThemeGenerator_WhenPresent()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1", new FakeGen()), Pal("p1"), ThemeMode.Light);
        var p = s.GeneratePalette("g", "G", new PaletteSeed("#2B579A"));
        Assert.Equal("FAKE", p.Name); // routed to the theme's generator

        // switching to a theme without a generator falls back to the default
        s.RegisterTheme(new FakeTheme("t2"));
        await s.SetThemeAsync("t2");
        Assert.Equal("#2B579A", s.GeneratePalette("g2", "G2", new PaletteSeed("#2B579A")).Light.Primary);
    }

    [Fact]
    public void RegisterTheme_And_Palette_NoDuplicates()
    {
        var s = Make(out _);
        s.RegisterTheme(new FakeTheme("t1"));
        s.RegisterPalette(Pal("p1"));
        Assert.Single(s.Themes);
        Assert.Single(s.Palettes);
    }

    [Fact]
    public void Themes_And_Palettes_ReturnCachedSnapshot_UntilMembershipChanges()
    {
        var s = Make(out _);

        // Repeated reads return the same cached instance (no per-access allocation).
        var themes1 = s.Themes;
        var palettes1 = s.Palettes;
        Assert.Same(themes1, s.Themes);
        Assert.Same(palettes1, s.Palettes);

        // Registering a new theme invalidates the theme snapshot only.
        s.RegisterTheme(new FakeTheme("t2"));
        Assert.NotSame(themes1, s.Themes);
        Assert.Same(palettes1, s.Palettes);
        Assert.Equal(2, s.Themes.Count);

        // Registering a new palette invalidates the palette snapshot.
        var palettes2 = s.Palettes;
        s.RegisterPalette(Pal("p2"));
        Assert.NotSame(palettes2, s.Palettes);
        Assert.Equal(2, s.Palettes.Count);

        // Registering a duplicate id is a no-op and keeps the cached snapshot.
        var themes2 = s.Themes;
        s.RegisterTheme(new FakeTheme("t2"));
        Assert.Same(themes2, s.Themes);
    }

    [Fact]
    public async Task ApplyDynamicPalette_SeedInstallsOneActivePalette()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1", new SeedGen()), Pal("p1"), ThemeMode.Light);
        var fired = 0;
        s.OnThemeChanged += () => { fired++; return Task.CompletedTask; };

        await s.ApplyDynamicPaletteAsync(new PaletteSeed("#2B579A"));

        Assert.True(s.IsDynamicPalette);
        Assert.Equal(Palette.DynamicId, s.CurrentPalette.Id);
        Assert.Equal("Dynamic", s.CurrentPalette.Source);
        Assert.Equal("#2B579A", s.CurrentPalette.Light.Primary);
        var dynamic = Assert.Single(s.Palettes, p => p.Id == Palette.DynamicId);
        Assert.Equal("Dynamic", dynamic.Source);
        Assert.Equal(1, fired);
        Assert.Contains($".{Css.Classes.Theme.ForPalette(Palette.DynamicId)}{{", injector.LastStaticCss);
    }

    [Fact]
    public async Task ApplyDynamicPalette_RepeatedCallReplacesInsteadOfAdding()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1", new SeedGen()), Pal("p1"), ThemeMode.Light);

        await s.ApplyDynamicPaletteAsync(new PaletteSeed("#2B579A"));
        await s.ApplyDynamicPaletteAsync(new PaletteSeed("#C2185B"));

        var dynamic = Assert.Single(s.Palettes, p => p.Id == Palette.DynamicId);
        Assert.Equal("#C2185B", dynamic.Light.Primary);
        Assert.Equal("#C2185B", s.CurrentPalette.Light.Primary);
        Assert.Equal(2, s.Palettes.Count);   // the registered p1 and the one dynamic palette
    }

    [Fact]
    public async Task ApplyDynamicPalette_CuratedPaletteKeepsItsColorsAndDropsTheAsset()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1", new SeedGen()), Pal("p1"), ThemeMode.Light);
        var curated = Pal("curated", light: "#123456", dark: "#654321") with { StyleAsset = "curated.css" };

        await s.ApplyDynamicPaletteAsync(curated);

        Assert.True(s.IsDynamicPalette);
        Assert.Equal(Palette.DynamicId, s.CurrentPalette.Id);
        Assert.Equal("Dynamic", s.CurrentPalette.Name);
        Assert.Equal("Dynamic", s.CurrentPalette.Source);
        Assert.Null(s.CurrentPalette.StyleAsset);
        Assert.Equal("#123456", s.CurrentPalette.Light.Primary);
        Assert.Single(s.Palettes, p => p.Id == Palette.DynamicId);
    }

    [Fact]
    public async Task ApplyDynamicPalette_InDarkModeInjectsTheDarkScheme()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1", new SeedGen()), Pal("p1"),
            ThemeMode.Dark, ThemeDelivery.Inject);

        await s.ApplyDynamicPaletteAsync(new PaletteSeed("#2B579A"));

        Assert.True(s.IsDark);
        Assert.Equal("#010203", injector.LastColors!.Primary);
    }

    [Fact]
    public async Task LeavingTheDynamicPalette_ClearsTheFlag()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1", new SeedGen()), Pal("p1"), ThemeMode.Light);
        await s.ApplyDynamicPaletteAsync(new PaletteSeed("#2B579A"));

        await s.SetPaletteAsync("p1");

        Assert.False(s.IsDynamicPalette);
        Assert.Equal("p1", s.CurrentPalette.Id);
    }
}
