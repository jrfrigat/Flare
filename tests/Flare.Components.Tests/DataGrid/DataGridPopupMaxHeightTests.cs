using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class DataGridPopupMaxHeightTests : FlareTestContext
{
    private record Fruit(string Name);

    private static readonly Fruit[] _items = [new("Apple"), new("Banana"), new("Cherry")];

    [Fact]
    public void FilterMenu_MaxHeight_WritesListCapVariable()
    {
        var cut = Render(Grid("20rem"));

        cut.Find($"button.{Css.Classes.DataGrid.FilterTrigger}").Click();

        var menu = cut.Find($".{Css.Classes.DataGrid.FilterMenu}");
        Assert.Contains($"{Css.Tokens.DataGridField.FilterMenuListMaxHeight}:20rem", menu.GetAttribute("style"));
    }

    [Fact]
    public void FilterMenu_Default_DoesNotWriteListCapVariable()
    {
        var cut = Render(Grid(null));

        cut.Find($"button.{Css.Classes.DataGrid.FilterTrigger}").Click();

        var menu = cut.Find($".{Css.Classes.DataGrid.FilterMenu}");
        Assert.DoesNotContain(Css.Tokens.DataGridField.FilterMenuListMaxHeight, menu.GetAttribute("style"));
    }

    private static RenderFragment Grid(string? filterMenuMaxHeight) => b =>
    {
        b.OpenComponent<FlareDataGrid<Fruit>>(0);
        b.AddAttribute(1, "Items", _items.AsEnumerable());
        b.AddAttribute(2, "FilterMode", DataGridFilterMode.Menu);
        if (filterMenuMaxHeight is not null)
            b.AddAttribute(3, "FilterMenuMaxHeight", filterMenuMaxHeight);
        b.AddAttribute(4, "Columns", (RenderFragment)(inner =>
        {
            inner.OpenComponent<FlareColumn<Fruit>>(10);
            inner.AddAttribute(11, "Title", "Name");
            inner.AddAttribute(12, "Field", (Func<Fruit, object?>)(f => f.Name));
            inner.AddAttribute(13, "Filterable", true);
            inner.CloseComponent();
        }));
        b.CloseComponent();
    };
}
