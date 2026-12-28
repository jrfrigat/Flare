using Flare.Components.Combobox;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class FlareOptionListTests : FlareTestContext
{
    private static readonly string[] _items = ["Alpha", "Beta", "Gamma"];

    private static IReadOnlyList<ComboboxRow<string>> Rows(params string[] items) =>
        items.Select((s, i) => new ComboboxRow<string>(false, null, s, i)).ToList();

    private static IReadOnlyList<ComboboxRow<string>> GroupedRows(Func<string, string> group, params string[] items)
    {
        var rows = new List<ComboboxRow<string>>();
        string? last = null;
        var optIdx = 0;
        foreach (var s in items)
        {
            var g = group(s);
            if (!string.Equals(g, last, StringComparison.Ordinal)) { last = g; rows.Add(new ComboboxRow<string>(true, g, default!, -1)); }
            rows.Add(new ComboboxRow<string>(false, null, s, optIdx++));
        }
        return rows;
    }

    [Fact]
    public void RendersRootListboxWithRole()
    {
        var cut = Render<FlareOptionList<string>>(p => p.Add(x => x.Rows, Rows(_items)));
        Assert.Equal("listbox", cut.Find($".{Css.Classes.Listbox.Root}").GetAttribute("role"));
    }

    [Fact]
    public void RendersOneOptionPerItem()
    {
        var cut = Render<FlareOptionList<string>>(p => p.Add(x => x.Rows, Rows(_items)));
        Assert.Equal(3, cut.FindAll($".{Css.Classes.Listbox.Option}").Count);
    }

    [Fact]
    public void GroupBy_RendersGroupHeaders()
    {
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, GroupedRows(s => s.StartsWith("A") ? "A" : "B", "Apple", "Avocado", "Banana")));

        var headers = cut.FindAll($".{Css.Classes.Listbox.GroupHeader}");
        Assert.Equal(2, headers.Count);
        Assert.Equal("A", headers[0].TextContent);
        Assert.Equal("B", headers[1].TextContent);
    }

    [Fact]
    public void Selected_AppliesSelectedClassAndCheck()
    {
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, Rows(_items))
            .Add(x => x.IsSelected, (Func<string, bool>)(s => s == "Beta"))
            .Add(x => x.ShowCheck, true));

        var opts = cut.FindAll($".{Css.Classes.Listbox.Option}");
        Assert.Contains(Css.Classes.Listbox.OptionSelected, opts[1].ClassName);
        Assert.DoesNotContain(Css.Classes.Listbox.OptionSelected, opts[0].ClassName);
        Assert.Equal("true", opts[1].GetAttribute("aria-selected"));
        Assert.Single(cut.FindAll($".{Css.Classes.Listbox.Check}"));
    }

    [Fact]
    public void HighlightedIndex_AppliesActiveClass()
    {
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, Rows(_items))
            .Add(x => x.HighlightedIndex, 2));

        var opts = cut.FindAll($".{Css.Classes.Listbox.Option}");
        Assert.Contains(Css.Classes.Listbox.OptionActive, opts[2].ClassName);
        Assert.DoesNotContain(Css.Classes.Listbox.OptionActive, opts[0].ClassName);
    }

    [Fact]
    public void ShowCheckbox_RendersLeadingVisualCheckboxes_NotNestedControls()
    {
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, Rows(_items))
            .Add(x => x.ShowCheckbox, true));

        // R8: a visual aria-hidden checkbox span per option, not a nested interactive FlareCheckbox.
        Assert.Equal(3, cut.FindAll($".{Css.Classes.Listbox.Option} .{Css.Classes.Listbox.Checkbox}").Count);
        Assert.Empty(cut.FindAll($".{Css.Classes.Listbox.Option} [role='checkbox']"));
    }

    [Fact]
    public void OnSelect_FiresWithClickedItem()
    {
        string? clicked = null;
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, Rows(_items))
            .Add(x => x.OnSelect, (string s) => clicked = s));

        cut.FindAll($".{Css.Classes.Listbox.Option}")[1].Click();
        Assert.Equal("Beta", clicked);
    }

    [Fact]
    public void Empty_ShownWhenNoRows()
    {
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, Rows())
            .Add(x => x.EmptyContent, (RenderFragment)(b => b.AddMarkupContent(0, "<div class=\"empty-slot\">none</div>"))));

        Assert.NotEmpty(cut.FindAll(".empty-slot"));
        Assert.Empty(cut.FindAll($".{Css.Classes.Listbox.Option}"));
    }

    [Fact]
    public void ItemTemplate_RendersCustomMarkup()
    {
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, Rows(_items))
            .Add(x => x.ItemTemplate, (RenderFragment<string>)(v => b => b.AddMarkupContent(0, $"<em class=\"tpl\">{v}</em>"))));

        Assert.Equal(3, cut.FindAll($".{Css.Classes.Listbox.Option} .tpl").Count);
    }

    [Fact]
    public void OptionClass_AppliedToEveryRow()
    {
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, Rows(_items))
            .Add(x => x.OptionClass, "host-opt"));

        Assert.Equal(3, cut.FindAll($".{Css.Classes.Listbox.Option}.host-opt").Count);
    }

    [Fact]
    public void Class_AppliedToRoot()
    {
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, Rows(_items))
            .Add(x => x.Class, "host-dropdown"));

        Assert.Contains("host-dropdown", cut.Find($".{Css.Classes.Listbox.Root}").ClassName);
    }

    [Fact]
    public void Rerender_UsesCurrentClassesStateLabelsAndCallbacks()
    {
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, Rows(_items))
            .Add(x => x.OptionClass, "old-option")
            .Add(x => x.IsSelected, s => s == "Beta")
            .Add(x => x.HighlightedIndex, 1));
        string? selected = null;
        cut.Render(p => p
            .Add(x => x.OptionClass, "new-option")
            .Add(x => x.IsSelected, s => s == "Gamma")
            .Add(x => x.HighlightedIndex, 2)
            .Add(x => x.Label, s => $"New {s}")
            .Add(x => x.OnSelect, (string s) => selected = s));

        Assert.Empty(cut.FindAll(".old-option"));
        var options = cut.FindAll("[role=option]");
        Assert.All(options, option => Assert.Contains("new-option", option.ClassList));
        Assert.Equal("false", options[1].GetAttribute("aria-selected"));
        Assert.DoesNotContain(Css.Classes.Listbox.OptionActive, options[1].ClassList);
        Assert.Contains(Css.Classes.Listbox.OptionSelected, options[2].ClassList);
        Assert.Contains(Css.Classes.Listbox.OptionActive, options[2].ClassList);
        Assert.Equal("New Gamma", options[2].TextContent.Trim());
        options[2].Click();
        Assert.Equal("Gamma", selected);

        cut.Render(p => p.Add(x => x.OptionClass, (string?)null));
        Assert.Empty(cut.FindAll(".new-option"));
        Assert.Equal(3, cut.FindAll($".{Css.Classes.Listbox.Option}").Count);
    }

    [Fact]
    public void Multiselectable_SetsAriaAttribute()
    {
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, Rows(_items))
            .Add(x => x.Multiselectable, true));

        Assert.True(cut.Find($".{Css.Classes.Listbox.Root}").HasAttribute("aria-multiselectable"));
    }

    [Fact]
    public void AutoVirtualMode_RendersTheScrollWindowAboveThreshold()
    {
        var rows = Rows(Enumerable.Range(0, 80).Select(i => $"Option {i}").ToArray());
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, rows)
            .Add(x => x.Virtualize, true)
            .Add(x => x.VirtualizeThreshold, 50));

        Assert.NotEmpty(cut.FindAll("[data-flare-virtual-spacer='before']"));
        Assert.Equal("80", cut.Find("[data-flare-virtual-spacer='before']").GetAttribute("data-flare-window-total"));
        Assert.Empty(cut.FindComponents<Microsoft.AspNetCore.Components.Web.Virtualization.Virtualize<ComboboxRow<string>>>());
    }

    [Fact]
    public void VirtualizeVirtualMode_KeepsTheFixedItemVirtualizer()
    {
        var rows = Rows(Enumerable.Range(0, 80).Select(i => $"Option {i}").ToArray());
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, rows)
            .Add(x => x.Virtualize, true)
            .Add(x => x.VirtualizeThreshold, 50)
            .Add(x => x.VirtualMode, VirtualizationMode.Virtualize));

        Assert.Empty(cut.FindAll("[data-flare-virtual-spacer='before']"));
        Assert.Single(cut.FindComponents<Microsoft.AspNetCore.Components.Web.Virtualization.Virtualize<ComboboxRow<string>>>());
    }
}
