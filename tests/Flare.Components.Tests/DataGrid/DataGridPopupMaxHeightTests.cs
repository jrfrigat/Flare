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

    [Fact]
    public void ColumnPicker_MaxHeight_WritesPanelCapVariable()
    {
        var cut = Render(GridWithPicker("12rem"));

        cut.Find($".{Css.Classes.DataGrid.ColumnPickerWrap} button").Click();

        var panel = cut.Find($".{Css.Classes.DataGrid.ColumnPicker}");
        Assert.Contains($"{Css.Tokens.DataGridField.ColumnPickerMaxHeight}:12rem", panel.GetAttribute("style"));
    }

    [Fact]
    public void ColumnPicker_Default_DoesNotWritePanelCapVariable()
    {
        var cut = Render(GridWithPicker(null));

        cut.Find($".{Css.Classes.DataGrid.ColumnPickerWrap} button").Click();

        var panel = cut.Find($".{Css.Classes.DataGrid.ColumnPicker}");
        Assert.DoesNotContain(Css.Tokens.DataGridField.ColumnPickerMaxHeight, panel.GetAttribute("style"));
    }

    [Fact]
    public void FilterBuilder_MaxHeight_WritesTreeCapVariable()
    {
        var cut = Render(GridWithBuilder("14rem"));

        cut.Find($".{Css.Classes.DataGrid.FilterBuilder} button").Click();

        var panel = cut.Find($".{Css.Classes.DataGrid.FilterBuilderPanel}");
        Assert.Contains($"{Css.Tokens.DataGridField.FilterBuilderMaxHeight}:14rem", panel.GetAttribute("style"));
    }

    [Fact]
    public void FilterBuilder_Default_DoesNotWriteTreeCapVariable()
    {
        var cut = Render(GridWithBuilder(null));

        cut.Find($".{Css.Classes.DataGrid.FilterBuilder} button").Click();

        var panel = cut.Find($".{Css.Classes.DataGrid.FilterBuilderPanel}");
        Assert.DoesNotContain(Css.Tokens.DataGridField.FilterBuilderMaxHeight, panel.GetAttribute("style"));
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

    private static RenderFragment GridWithPicker(string? columnPickerMaxHeight) => b =>
    {
        b.OpenComponent<FlareDataGrid<Fruit>>(0);
        b.AddAttribute(1, "Items", _items.AsEnumerable());
        b.AddAttribute(2, "ShowColumnPicker", true);
        if (columnPickerMaxHeight is not null)
            b.AddAttribute(3, "ColumnPickerMaxHeight", columnPickerMaxHeight);
        b.AddAttribute(4, "Columns", (RenderFragment)(inner =>
        {
            inner.OpenComponent<FlareColumn<Fruit>>(10);
            inner.AddAttribute(11, "Title", "Name");
            inner.AddAttribute(12, "Field", (Func<Fruit, object?>)(f => f.Name));
            inner.CloseComponent();
            inner.OpenComponent<FlareColumn<Fruit>>(13);
            inner.AddAttribute(14, "Title", "Role");
            inner.AddAttribute(15, "Field", (Func<Fruit, object?>)(f => f.Name.Length));
            inner.CloseComponent();
        }));
        b.CloseComponent();
    };

    private static RenderFragment GridWithBuilder(string? builderMaxHeight) => b =>
    {
        b.OpenComponent<FlareDataGrid<Fruit>>(0);
        b.AddAttribute(1, "Items", _items.AsEnumerable());
        b.AddAttribute(2, "Columns", (RenderFragment)(inner =>
        {
            inner.OpenComponent<FlareColumn<Fruit>>(10);
            inner.AddAttribute(11, "Title", "Name");
            inner.AddAttribute(12, "Field", (Func<Fruit, object?>)(f => f.Name));
            inner.AddAttribute(13, "Filterable", true);
            inner.CloseComponent();
        }));
        b.AddAttribute(3, "ToolbarContent", (RenderFragment)(toolbar =>
        {
            toolbar.OpenComponent<DataGridFilterBuilder<Fruit>>(10);
            if (builderMaxHeight is not null)
                toolbar.AddAttribute(11, "MaxHeight", builderMaxHeight);
            toolbar.CloseComponent();
        }));
        b.CloseComponent();
    };
}
