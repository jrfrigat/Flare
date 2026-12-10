using Flare.Components.Kanban;
using Flare.Css.Tokens.Kanban;
using Flare.Theming;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The package's own token contract: every value a theme would otherwise hard-code comes from a base
/// token, and the card/column anatomy reads its values from those tokens rather than literals.
/// </summary>
public sealed class KanbanTokenTests : FlareTestContext
{
    [Fact]
    public void DefaultsComeFromBaseTokens()
    {
        var flat = new KanbanTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S1), flat[Vars.FocusRingOffset]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Border.Width)} * 3)", flat[Vars.ColumnAccentWidth]);
    }

    [Fact]
    public void DescriptionRendersItsClassWithoutInlineSpacing()
    {
        var cut = Render<FlareKanban>(p => p
            .Add(x => x.Columns, [new KanbanColumn("todo", "To do")])
            .Add(x => x.Cards, [new KanbanCard("card-1", "todo", "Title", "Description")]));

        var description = cut.Find(".flare-kanban__card-description");
        Assert.Equal("Description", description.TextContent);
        Assert.Null(description.GetAttribute("style"));
    }

    [Fact]
    public void ColoredColumnsCarryTheAccentVariable()
    {
        var cut = Render<FlareKanban>(p => p
            .Add(x => x.Columns, [new KanbanColumn("todo", "To do", "#6366f1"), new KanbanColumn("done", "Done")])
            .Add(x => x.Cards, Array.Empty<KanbanCard>()));

        var headers = cut.FindAll(".flare-kanban__col-header");
        Assert.Contains("--_kanban-column-accent: #6366f1", headers[0].GetAttribute("style"));
        Assert.DoesNotContain("--_kanban-column-accent", headers[1].GetAttribute("style") ?? string.Empty);
    }
}
