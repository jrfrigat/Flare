using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.Tests;

public class MultiSelectSelectAllKeyboardTests : FlareTestContext
{
    private static readonly string[] Cities = ["Berlin", "Boston", "Paris"];
    private static string Control => $".{Css.Classes.Multiselect.Control}";
    private static string SearchInput => $"input.{Css.Classes.Select.Search}";
    private static string SelectAllRow => $".{Css.Classes.Multiselect.OptionSelectAll}";

    private static KeyboardEventArgs CtrlA => new() { Key = "a", CtrlKey = true };

    private static void Open(IRenderedComponent<FlareMultiSelect<string>> cut)
        => cut.Find(Control).Click();

    private IRenderedComponent<FlareMultiSelect<string>> RenderCities(
        Action<ComponentParameterCollectionBuilder<FlareMultiSelect<string>>>? configure = null,
        List<IReadOnlyList<string>>? captured = null)
        => Render<FlareMultiSelect<string>>(p =>
        {
            p.Add(x => x.Items, Cities).Add(x => x.ShowSelectAll, true);
            if (captured is not null)
                p.Add(x => x.ValuesChanged, EventCallback.Factory.Create<IReadOnlyList<string>>(
                    captured, v => captured.Add(v)));
            configure?.Invoke(p);
        });

    [Fact]
    public void CtrlA_TogglesEveryVisibleItem()
    {
        var captured = new List<IReadOnlyList<string>>();
        var cut = RenderCities(captured: captured);
        Open(cut);

        cut.Find(Control).KeyDown(CtrlA);
        Assert.Equal(Cities, captured[^1]);

        cut.Find(Control).KeyDown(CtrlA);
        Assert.Empty(captured[^1]);
    }

    [Fact]
    public void CtrlA_SkipsDisabledItems()
    {
        var captured = new List<IReadOnlyList<string>>();
        var cut = RenderCities(p => p.Add(x => x.ItemDisabled, s => s == "Boston"), captured);
        Open(cut);

        cut.Find(Control).KeyDown(CtrlA);

        Assert.Equal(["Berlin", "Paris"], captured[^1]);
    }

    [Fact]
    public void CtrlA_StopsAtMaxSelections()
    {
        var captured = new List<IReadOnlyList<string>>();
        var cut = RenderCities(p => p.Add(x => x.MaxSelections, 2), captured);
        Open(cut);

        cut.Find(Control).KeyDown(CtrlA);

        Assert.Equal(2, captured[^1].Count);
    }

    [Fact]
    public void CtrlA_AppliesToTheFilteredRows()
    {
        var captured = new List<IReadOnlyList<string>>();
        var cut = RenderCities(p => p.Add(x => x.Searchable, true), captured);
        cut.Find(SearchInput).Input("ber");

        cut.Find(SearchInput).KeyDown(CtrlA);

        Assert.Equal(["Berlin"], captured[^1]);
    }

    [Fact]
    public void CtrlA_DoesNothingWithoutSelectAll()
    {
        var captured = new List<IReadOnlyList<string>>();
        var cut = Render<FlareMultiSelect<string>>(p => p
            .Add(x => x.Items, Cities)
            .Add(x => x.ValuesChanged, EventCallback.Factory.Create<IReadOnlyList<string>>(
                captured, v => captured.Add(v))));
        Open(cut);

        cut.Find(Control).KeyDown(CtrlA);

        Assert.Empty(captured);
    }

    [Fact]
    public void SelectAllRow_UsesOptionSelectionAndCountsInTheSet()
    {
        var cut = Render<FlareMultiSelect<string>>(p => p
            .Add(x => x.Items, Cities)
            .Add(x => x.ShowSelectAll, true)
            .Add(x => x.Values, new[] { "Berlin" }));
        Open(cut);

        var row = cut.Find(SelectAllRow);
        Assert.Equal("false", row.GetAttribute("aria-selected"));
        Assert.Null(row.GetAttribute("aria-checked"));
        Assert.Equal("Select all (some selected)", row.GetAttribute("aria-label"));
        Assert.Equal("1", row.GetAttribute("aria-posinset"));
        Assert.Equal("4", row.GetAttribute("aria-setsize"));
        Assert.Equal("Control+A Meta+A", cut.Find(Control).GetAttribute("aria-keyshortcuts"));

        var options = cut.FindAll("[role=option]");
        Assert.Equal("2", options[1].GetAttribute("aria-posinset"));
        Assert.Equal("4", options[1].GetAttribute("aria-setsize"));
        Assert.Contains("Berlin", options[1].TextContent);

        cut.Find(Control).KeyDown(CtrlA);

        row = cut.Find(SelectAllRow);
        Assert.Equal("true", row.GetAttribute("aria-selected"));
        Assert.Null(row.GetAttribute("aria-label"));
    }

    [Fact]
    public void Options_CountFromOneWithoutSelectAll()
    {
        var cut = Render<FlareMultiSelect<string>>(p => p.Add(x => x.Items, Cities));
        Open(cut);

        var options = cut.FindAll("[role=option]");
        Assert.Equal("1", options[0].GetAttribute("aria-posinset"));
        Assert.Equal("3", options[0].GetAttribute("aria-setsize"));
    }

    [Fact]
    public void Keyshortcut_IsAbsentWithoutSelectAll()
    {
        var cut = Render<FlareMultiSelect<string>>(p => p.Add(x => x.Items, Cities));

        Assert.Null(cut.Find(Control).GetAttribute("aria-keyshortcuts"));
    }
}
