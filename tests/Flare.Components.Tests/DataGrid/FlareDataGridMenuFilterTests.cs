using Flare.Components.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Flare.Components.Tests;

public class FlareDataGridMenuFilterTests : FlareTestContext
{
    private record Fruit(string Name);

    private static readonly Fruit[] _items = [new("Apple"), new("Banana"), new("Cherry")];

    [Fact]
    public void MenuMode_RendersTriggerButton_NotInlineFilterRow()
    {
        var cut = Render(Grid());
        Assert.Single(cut.FindAll($"button.{Css.Classes.DataGrid.FilterTrigger}"));
        // Menu mode must not also render the always-on inline filter row.
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.FilterRow}"));
    }

    [Fact]
    public void Trigger_TogglesPanel()
    {
        var cut = Render(Grid());
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.FilterMenu}"));
        cut.Find($"button.{Css.Classes.DataGrid.FilterTrigger}").Click();
        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.FilterMenu}"));
        cut.Find($"button.{Css.Classes.DataGrid.FilterTrigger}").Click();
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.FilterMenu}"));
    }

    [Fact]
    public async Task StandardPopupDismiss_ClosesTheMenu()
    {
        var cut = Render(Grid());
        cut.Find($"button.{Css.Classes.DataGrid.FilterTrigger}").Click(); // open
        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.FilterMenu}"));

        // The standard popup reports a pointer-down outside the widget, a focus-out escaping it and
        // Escape through this one callback; JS interop arrives on the renderer's dispatcher.
        await cut.InvokeAsync(() => cut.FindComponent<FlarePopup>().Instance.DismissFromJs());

        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.FilterMenu}")));
    }

    [Fact]
    public void ApplyFilter_FiltersRows_AndMarksTriggerActive()
    {
        var cut = Render(Grid());
        cut.Find($"button.{Css.Classes.DataGrid.FilterTrigger}").Click(); // open

        // Fields in order: [0] search box, [1] operator select, [2] condition value input.
        var valueField = cut.FindAll($".{Css.Classes.DataGrid.FilterMenuField}")[2];
        valueField.QuerySelector("input")!.Input("Ban"); // default operator = contains; all values stay checked

        // Apply is the filled button in the actions row.
        cut.FindAll($".{Css.Classes.DataGrid.FilterMenuActions} button")[^1].Click();

        var rows = cut.FindAll($"tr.{Css.Classes.DataGrid.Row}");
        Assert.Single(rows);
        Assert.Contains("Banana", rows[0].TextContent);
        Assert.Single(cut.FindAll($"button.{Css.Classes.DataGrid.FilterTriggerActive}"));
    }

    [Fact]
    public void MenuOperator_ShowsAnIconNextToTheLocalizedLabel()
    {
        var cut = Render(Grid());
        cut.Find($"button.{Css.Classes.DataGrid.FilterTrigger}").Click();

        // Field [1] is the operator select; its closed value renders through ItemTemplate, so the
        // chosen operator already shows its icon and label before the list opens.
        var opField = cut.FindAll($".{Css.Classes.DataGrid.FilterMenuField}")[1];
        var row = opField.QuerySelector($"span.{Css.Classes.DataGrid.FilterOp}");
        Assert.NotNull(row);
        Assert.NotNull(row!.QuerySelector("svg"));
        Assert.Contains("contains", row.TextContent);
    }

    [Fact]
    public void TypingInTheMenu_ReRendersOnlyThePopup_NotTheGridOrItsValues()
    {
        var headerRenders = 0;
        var fieldCalls = 0;
        var cut = Render(Grid(() => headerRenders++, item => { fieldCalls++; return item.Name; }));
        cut.Find($"button.{Css.Classes.DataGrid.FilterTrigger}").Click(); // open

        // The header fragment runs on every grid render, and every cell read runs through the field
        // selector. Either count growing means the grid itself re-rendered.
        var headerAtOpen = headerRenders;
        var valueReadsAtOpen = fieldCalls;

        cut.FindAll($".{Css.Classes.DataGrid.FilterMenuField}")[0].QuerySelector("input")!.Input("a");
        cut.FindAll($".{Css.Classes.DataGrid.FilterMenuField}")[2].QuerySelector("input")!.Input("Ban");

        Assert.Equal(headerAtOpen, headerRenders);
        Assert.Equal(valueReadsAtOpen, fieldCalls);
    }

    [Fact]
    public void TogglingACheckbox_ReRendersOnlyThePopup_NotTheGrid()
    {
        var headerRenders = 0;
        var cut = Render(Grid(() => headerRenders++));
        cut.Find($"button.{Css.Classes.DataGrid.FilterTrigger}").Click(); // open
        var headerAtOpen = headerRenders;

        var boxes = cut.Find($".{Css.Classes.DataGrid.FilterMenuListScroll}")
            .QuerySelectorAll("input[type=checkbox]");
        Assert.Equal(3, boxes.Length);
        boxes[^1].Change(false); // uncheck Cherry

        Assert.Equal(headerAtOpen, headerRenders);
    }

    [Fact]
    public void TriggerIcon_IsAnOutlineFunnelUntilAFilterApplies()
    {
        var cut = Render(Grid());
        var trigger = cut.Find($"button.{Css.Classes.DataGrid.FilterTrigger}");
        // The outlined funnel artwork starts at M440-160; the filled one at M4.25.
        Assert.StartsWith("M440-160", trigger.QuerySelector("svg path")!.GetAttribute("d"));

        trigger.Click(); // open
        cut.FindAll($".{Css.Classes.DataGrid.FilterMenuField}")[2].QuerySelector("input")!.Input("Ban");
        cut.FindAll($".{Css.Classes.DataGrid.FilterMenuActions} button")[^1].Click();

        trigger = cut.Find($"button.{Css.Classes.DataGrid.FilterTrigger}");
        Assert.StartsWith("M4.25", trigger.QuerySelector("svg path")!.GetAttribute("d"));
    }

    [Fact]
    public void UncheckingAValue_AppliesAnInFilter()
    {
        var cut = Render(Grid());
        cut.Find($"button.{Css.Classes.DataGrid.FilterTrigger}").Click();

        var boxes = cut.Find($".{Css.Classes.DataGrid.FilterMenuListScroll}")
            .QuerySelectorAll("input[type=checkbox]");
        boxes[^1].Change(false); // drop Cherry, keep Apple and Banana

        cut.FindAll($".{Css.Classes.DataGrid.FilterMenuActions} button")[^1].Click();

        var rows = cut.FindAll($"tr.{Css.Classes.DataGrid.Row}");
        Assert.Equal(2, rows.Count);
        var text = string.Join("|", rows.Select(r => r.TextContent));
        Assert.Contains("Apple", text);
        Assert.Contains("Banana", text);
        Assert.DoesNotContain("Cherry", text);
    }

    // A grid whose column reads through a caller-supplied selector, so a test can count how often
    // the values are read; an optional header fragment counts the grid's own renders.
    private static RenderFragment Grid(Action? onHeader = null, Func<Fruit, object?>? field = null) => b =>
    {
        b.OpenComponent<FlareDataGrid<Fruit>>(0);
        b.AddAttribute(1, "Items", _items.AsEnumerable());
        b.AddAttribute(2, "FilterMode", DataGridFilterMode.Menu);
        b.AddAttribute(3, "Columns", (RenderFragment)(inner =>
        {
            inner.OpenComponent<FlareColumn<Fruit>>(10);
            inner.AddAttribute(11, "Title", "Name"); // key "Name" resolves the property for the pipeline
            inner.AddAttribute(12, "Field", field ?? (Func<Fruit, object?>)(f => f.Name));
            inner.AddAttribute(13, "Sortable", true);
            inner.AddAttribute(14, "Filterable", true);
            if (onHeader is not null)
            {
                inner.AddAttribute(15, "TitleContent", (RenderFragment)(header =>
                {
                    onHeader();
                    header.AddContent(0, "Name");
                }));
            }
            inner.CloseComponent();
        }));
        b.CloseComponent();
    };
}
