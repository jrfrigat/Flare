using Flare.Abstractions;
using Flare.Components.Kanban;
using Flare.Css.Tokens.Kanban;
using Flare.Theme.Aero;
using Flare.Theme.FluentUI2;
using Flare.Theme.FluentUI2.Tokens;
using Flare.Theme.LiquidGlass;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theming;
using Flare.Theme.VisualStudio;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The kanban's per-theme contracts: the package defaults name the theme's base roles, and each
/// theme gives those roles the values the board's language expects.
/// </summary>
public sealed class KanbanSpecTokensTests
{
    [Fact]
    public void Md3Expressive_BoardUsesTheExpressiveRoleMap() => AssertMaterialBoard(new MaterialDesign3ExpressiveTheme());

    [Fact]
    public void Md3_BoardUsesTheMaterialRoleMap() => AssertMaterialBoard(new MaterialDesign3Theme());

    [Fact]
    public void Md2_BoardUsesTheM2RoleMap()
    {
        var theme = new MaterialDesign2Theme();
        var flat = theme.Design.FlattenDesign();
        var colors = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId).Light;
        var board = new KanbanTokens().FlattenTokens();

        // The board's own defaults are the base roles themselves.
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), board[Vars.SurfaceContainerLow]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), board[Vars.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), board[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), board[Vars.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), board[Vars.SecondaryContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), board[Vars.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), board[Vars.ShapeSmall]);

        // The M2 values those roles resolve to; the column and the card take the 4px shape.
        Assert.Equal("#FAFAFA", colors.SurfaceContainerLow);
        Assert.Equal("#F5F5F5", colors.SurfaceContainer);
        Assert.Equal("#FFFFFF", colors.Surface);
        Assert.Equal("#E0E0E0", colors.OutlineVariant);
        Assert.Equal("#018786", colors.SecondaryContainer);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);
    }

    [Fact]
    public void Fluent2_BoardUsesTheNeutralRoleMap()
    {
        var theme = new FluentUI2Theme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var board = new KanbanTokens().FlattenTokens();

        // The board's own defaults are the base roles themselves.
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), board[Vars.SurfaceContainerLow]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), board[Vars.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), board[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), board[Vars.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), board[Vars.SecondaryContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), board[Vars.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), board[Vars.ShapeSmall]);

        Assert.Equal("#F5F5F5", palette.Light.SurfaceContainerLow);
        Assert.Equal("#EBEBEB", palette.Light.SurfaceContainer);
        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#E0E0E0", palette.Light.OutlineVariant);
        Assert.Equal("#EBEBEB", palette.Light.SecondaryContainer);
        Assert.Equal("#242424", palette.Light.OnSecondaryContainer);
        Assert.Equal("6px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);

        // Fluent's own card plane is background1; the dark surface is darker than it. The add-on
        // token record is not part of a theme, so an app maps KanbanTokens to reach background1.
        Assert.Equal("#1A1A1A", palette.Dark.Surface);
        Assert.Equal("#292929", Fluent2Palettes.Blue.DarkTokens![FluentCssVars.NeutralBg1]);
    }

    [Fact]
    public void Aero_BoardUsesTheGlassRoleMap()
    {
        var theme = new AeroTheme();
        var flat = theme.Design.FlattenDesign();
        var colors = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId).Light;
        var board = new KanbanTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), board[Vars.SurfaceContainerLow]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), board[Vars.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), board[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), board[Vars.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), board[Vars.SecondaryContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), board[Vars.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), board[Vars.ShapeSmall]);

        // Aero's glass planes: the blue-grey container ladder, the 1px frame and the 3px chrome corner.
        Assert.Equal("#F4F7FB", colors.SurfaceContainerLow);
        Assert.Equal("#E9EFF5", colors.SurfaceContainer);
        Assert.Equal("#FFFFFF", colors.Surface);
        Assert.Equal("#BCC7D2", colors.OutlineVariant);
        Assert.Equal("#EAEAEA", colors.SecondaryContainer);
        Assert.Equal("#1C1C1C", colors.OnSecondaryContainer);
        Assert.Equal("3px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("3px", flat[Flare.Css.Tokens.Shape.Small]);
    }

    [Fact]
    public void LiquidGlass_BoardUsesTheGlassRoleMap()
    {
        var theme = new LiquidGlassTheme();
        var flat = theme.Design.FlattenDesign();
        var colors = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId).Light;
        var board = new KanbanTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), board[Vars.SurfaceContainerLow]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), board[Vars.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), board[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), board[Vars.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), board[Vars.SecondaryContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), board[Vars.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), board[Vars.ShapeSmall]);

        // The iOS palette and the continuous corners: 14px on the column, 10px on the card.
        Assert.Equal("#FBFBFD", colors.SurfaceContainerLow);
        Assert.Equal("#F2F2F7", colors.SurfaceContainer);
        Assert.Equal("#FFFFFF", colors.Surface);
        Assert.Equal("#E5E5EA", colors.OutlineVariant);
        Assert.Equal("#E9E9EB", colors.SecondaryContainer);
        Assert.Equal("#1C1C1E", colors.OnSecondaryContainer);
        Assert.Equal("14px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("10px", flat[Flare.Css.Tokens.Shape.Small]);
    }

    [Fact]
    public void VisualStudio_BoardUsesTheIDERoleMap()
    {
        var theme = new VisualStudioTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var board = new KanbanTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), board[Vars.SurfaceContainerLow]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), board[Vars.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), board[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), board[Vars.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), board[Vars.SecondaryContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), board[Vars.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), board[Vars.ShapeSmall]);

        // The light IDE: the neutral container ladder and the 4px chrome corner.
        Assert.Equal("#F5F5F7", palette.Light.SurfaceContainerLow);
        Assert.Equal("#EEEEF2", palette.Light.SurfaceContainer);
        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#E4E4E8", palette.Light.OutlineVariant);
        Assert.Equal("#E9E9EC", palette.Light.SecondaryContainer);
        Assert.Equal("#1E1E1E", palette.Light.OnSecondaryContainer);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);

        // The dark shell keeps the same ladder one step off the tool-window chrome.
        Assert.Equal("#1E1E1E", palette.Dark.Surface);
        Assert.Equal("#262626", palette.Dark.SurfaceContainerLow);
        Assert.Equal("#2C2C2C", palette.Dark.SurfaceContainer);
    }

    private static void AssertMaterialBoard(ITheme theme)
    {
        var flat = theme.Design.FlattenDesign();
        var colors = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId).Light;
        var board = new KanbanTokens().FlattenTokens();

        // The board's own defaults are the base roles themselves.
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), board[Vars.SurfaceContainerLow]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), board[Vars.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), board[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), board[Vars.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), board[Vars.SecondaryContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), board[Vars.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), board[Vars.ShapeSmall]);

        // The values those roles resolve to in the Material era.
        Assert.Equal("#F7F2FA", colors.SurfaceContainerLow);
        Assert.Equal("#F3EDF7", colors.SurfaceContainer);
        Assert.Equal("#FEF7FF", colors.Surface);
        Assert.Equal("#CAC4D0", colors.OutlineVariant);
        Assert.Equal("#E8DEF8", colors.SecondaryContainer);
        Assert.Equal("12px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("8px", flat[Flare.Css.Tokens.Shape.Small]);
    }
}
