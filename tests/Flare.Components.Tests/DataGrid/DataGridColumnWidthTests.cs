using Bunit;
using Flare.Components;
using Microsoft.AspNetCore.Components;
using System.Text.Json;

namespace Flare.Components.Tests;

// A width the user sets by resizing the header. The JS gesture applies it to the DOM itself, so the
// grid must not run the layout sync again for every step; a step that changes the layout mode still
// has to sync, because only then does the rendered table catch up with the gesture.
public sealed class DataGridColumnWidthTests : FlareTestContext
{
    private const string Module = "./_content/Flare.Components/js/flare-components.js";
    private const string InitHandles = "FlareDataGrid.initAllResizeHandles";
    private const string FrozenOffsets = "FlareDataGrid.updateFrozenOffsets";

    private sealed record Row(string Name, string City);

    private static readonly Row[] _rows = [new("Ada", "London")];

    private static RenderFragment Columns(bool declaredWidths) => b =>
    {
        b.OpenComponent<FlareColumn<Row>>(0);
        b.AddAttribute(1, "Title", "Name");
        b.AddAttribute(2, "Field", (Func<Row, object?>)(r => r.Name));
        if (declaredWidths) b.AddAttribute(3, "Width", "120px");
        b.AddAttribute(4, "Resizable", true);
        b.AddAttribute(5, "Frozen", true);
        b.CloseComponent();

        b.OpenComponent<FlareColumn<Row>>(6);
        b.AddAttribute(7, "Title", "City");
        b.AddAttribute(8, "Field", (Func<Row, object?>)(r => r.City));
        if (declaredWidths) b.AddAttribute(9, "Width", "160px");
        b.AddAttribute(10, "Resizable", true);
        b.CloseComponent();
    };

    private IRenderedComponent<FlareDataGrid<Row>> RenderGrid(bool declaredWidths)
        => Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.Columns, Columns(declaredWidths)));

    private static int Calls(BunitJSModuleInterop module, string identifier) =>
        module.Invocations.Identifiers.Contains(identifier) ? module.Invocations[identifier].Count : 0;

    private static string? HeaderStyle(IRenderedComponent<FlareDataGrid<Row>> cut, int index) =>
        cut.FindAll("thead th")[index].GetAttribute("style");

    [Fact]
    public async Task ResizeStep_OnAnAlreadySizedTable_DoesNotRepeatTheLayoutSync()
    {
        var module = JSInterop.SetupModule(Module);
        var cut = RenderGrid(declaredWidths: true);

        cut.WaitForAssertion(() => Assert.Equal(1, Calls(module, InitHandles)));
        Assert.Equal(1, Calls(module, FrozenOffsets));

        await cut.InvokeAsync(() => cut.Instance.OnColumnResized("Name", 180));
        await cut.InvokeAsync(() => cut.Instance.OnColumnResized("Name", 200));

        cut.WaitForAssertion(() => Assert.Contains("width:200px", HeaderStyle(cut, 0)));
        Assert.Equal(1, Calls(module, InitHandles));
        Assert.Equal(1, Calls(module, FrozenOffsets));
    }

    [Fact]
    public async Task FirstResize_OnAnUnfixedTable_StillRunsTheLayoutSync()
    {
        var module = JSInterop.SetupModule(Module);
        var cut = RenderGrid(declaredWidths: false);

        cut.WaitForAssertion(() => Assert.Equal(1, Calls(module, InitHandles)));

        // The first width turns the table from free layout into a fixed one; the C# render changes
        // the table, so the sync has to follow it.
        await cut.InvokeAsync(() => cut.Instance.OnColumnResized("Name", 180));

        cut.WaitForAssertion(() => Assert.Equal(2, Calls(module, InitHandles)));
        Assert.Equal(2, Calls(module, FrozenOffsets));
        cut.WaitForAssertion(() => Assert.Contains("width:180px", HeaderStyle(cut, 0)));
    }

    [Fact]
    public async Task Reset_ReturnsTheColumnToItsDeclaredWidthAndDropsTheSavedKey()
    {
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.Columns, Columns(declaredWidths: true))
            .Add(x => x.PersistStateKey, "reset-key"));

        await cut.InvokeAsync(() => cut.Instance.OnColumnResized("Name", 180));
        cut.WaitForAssertion(() => Assert.Contains("width:180px", HeaderStyle(cut, 0)));

        using (var saved = JsonDocument.Parse(LastSavedState()))
            Assert.Equal(180, saved.RootElement.GetProperty("columnWidths").GetProperty("Name").GetDouble());

        await cut.InvokeAsync(() => cut.Instance.ResetColumnWidth("Name"));

        cut.WaitForAssertion(() => Assert.Contains("width:120px", HeaderStyle(cut, 0)));
        using (var saved = JsonDocument.Parse(LastSavedState()))
            Assert.Equal(JsonValueKind.Null, saved.RootElement.GetProperty("columnWidths").ValueKind);
    }

    private string LastSavedState() =>
        (string)JSInterop.Invocations["localStorage.setItem"]
            .Last(i => (string?)i.Arguments[0] == "reset-key").Arguments[1]!;
}
