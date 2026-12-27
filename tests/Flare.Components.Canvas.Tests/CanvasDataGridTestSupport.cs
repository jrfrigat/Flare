using System.Diagnostics.CodeAnalysis;
using Flare.Components.Canvas.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Flare.Components.Tests;

public sealed class CanvasRow
{
    public int Id { get; init; }
    public string Name { get; set; } = "";
    public decimal Amount { get; set; }
    public bool Active { get; set; }
    public DateOnly? When { get; set; }
    public string? Note { get; set; }
    public string Role { get; set; } = "";
}

public sealed class FakeCanvasJsService : ICanvasDataGridJsService
{
    public int AttachCalls;
    public int DetachCalls;
    public int RefreshCalls;
    public int Overscan;
    public string[] Keys = [];
    public string[] Aligns = [];
    public string[] Widths = [];
    public bool[] Frozen = [];
    public bool[] FrozenRight = [];
    public int SelectionCalls;
    public int LastSelectionMode = -1;
    public int[] SelectedRows = [];
    public bool[] Sortable = [];
    public bool[] Editable = [];
    public bool[] Selectable = [];
    public bool[] FilterMenu = [];
    public bool[] BooleanColumn = [];
    public string BoolOnPath = "";
    public string BoolOffPath = "";
    public int SelectAllCalls;
    public int GetSelectionRangeCalls;
    public int[]? SelectionRange;
    public int[] SortColumns = [];
    public bool[] SortDescending = [];
    public int SortCalls;
    public int LastRowCount;
    public int LastRevision;
    public bool LastResetScroll;
    public int RowsCalls;
    public int EditModeCalls;
    public bool LastCellEditMode;
    public int ColumnsCalls;
    public string[] Subtitles = [];
    public bool[] HeaderDisabled = [];
    public int ColumnHeadersCalls;
    public bool LastReorderable;
    public int ReorderableCalls;

    public ValueTask AttachAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(
        ElementReference host, DotNetObjectReference<T> dotNetRef, int rowCount, string sortUpPath, string sortDownPath,
        int rowOverscan, string boolOnPath, string boolOffPath) where T : class
    {
        AttachCalls++;
        Overscan = rowOverscan;
        BoolOnPath = boolOnPath;
        BoolOffPath = boolOffPath;
        return ValueTask.CompletedTask;
    }

    public ValueTask SetColumnsAsync(ElementReference host, string[] keys, string[] titles, string[] widths, string[] aligns,
        bool[] frozen, bool[] frozenRight, bool[] resizable, bool[] sortable, bool[] editable, bool[] selectable, bool[] filterMenu, bool[] booleanColumn)
    {
        ColumnsCalls++;
        Keys = keys;
        Widths = widths;
        Aligns = aligns;
        Frozen = frozen;
        FrozenRight = frozenRight;
        Sortable = sortable;
        Editable = editable;
        Selectable = selectable;
        FilterMenu = filterMenu;
        BooleanColumn = booleanColumn;
        return ValueTask.CompletedTask;
    }

    public ValueTask SetColumnHeadersAsync(ElementReference host, string[] subtitles, bool[] headerDisabled)
    {
        ColumnHeadersCalls++;
        Subtitles = subtitles;
        HeaderDisabled = headerDisabled;
        return ValueTask.CompletedTask;
    }

    public ValueTask SetReorderableAsync(ElementReference host, bool reorderable)
    {
        ReorderableCalls++;
        LastReorderable = reorderable;
        return ValueTask.CompletedTask;
    }

    public ValueTask SetSelectionAsync(ElementReference host, int selectionMode, int[] selectedRows)
    {
        SelectionCalls++;
        LastSelectionMode = selectionMode;
        SelectedRows = selectedRows;
        return ValueTask.CompletedTask;
    }

    public ValueTask SetSortAsync(ElementReference host, int[] columns, bool[] descending)
    {
        SortColumns = columns;
        SortDescending = descending;
        SortCalls++;
        return ValueTask.CompletedTask;
    }

    public ValueTask SetEditModeAsync(ElementReference host, bool cellEditMode)
    {
        EditModeCalls++;
        LastCellEditMode = cellEditMode;
        return ValueTask.CompletedTask;
    }

    public ValueTask SetRowsAsync(ElementReference host, int rowCount, int revision, bool resetScroll)
    {
        LastRowCount = rowCount;
        LastRevision = revision;
        LastResetScroll = resetScroll;
        RowsCalls++;
        return ValueTask.CompletedTask;
    }

    public ValueTask RefreshThemeAsync(ElementReference host)
    {
        RefreshCalls++;
        return ValueTask.CompletedTask;
    }

    public ValueTask SelectAllCellsAsync(ElementReference host)
    {
        SelectAllCalls++;
        return ValueTask.CompletedTask;
    }

    public ValueTask<int[]?> GetSelectionRangeAsync(ElementReference host)
    {
        GetSelectionRangeCalls++;
        return ValueTask.FromResult(SelectionRange);
    }

    public ValueTask DetachAsync(ElementReference host)
    {
        DetachCalls++;
        return ValueTask.CompletedTask;
    }
}

public sealed class FakeClipboard : IFlareClipboard
{
    public string? Text;
    public string? Html;
    public string ReadValue = "";

    public ValueTask CopyAsync(string text)
    {
        Text = text;
        Html = null;
        return ValueTask.CompletedTask;
    }

    public ValueTask CopyHtmlAsync(string text, string html)
    {
        Text = text;
        Html = html;
        return ValueTask.CompletedTask;
    }

    public ValueTask<string> ReadAsync() => ValueTask.FromResult(ReadValue);
}

public abstract class CanvasGridTestContext : FlareTestContext
{
    protected FakeCanvasJsService Js { get; } = new();
    protected FakeClipboard Clipboard { get; } = new();

    protected CanvasGridTestContext()
    {
        Services.AddSingleton<ICanvasDataGridJsService>(Js);
        Services.AddSingleton<IFlareClipboard>(Clipboard);
    }

    protected static CanvasRow[] SampleRows() =>
    [
        new() { Id = 1, Name = "Alpha", Amount = 12.5m, Active = true, When = new DateOnly(2026, 1, 2), Note = null, Role = "Engineer" },
        new() { Id = 2, Name = "Beta", Amount = 3m, Active = false, When = null, Note = "n", Role = "Designer" },
        new() { Id = 3, Name = "Alpine", Amount = 100m, Active = true, When = new DateOnly(2026, 2, 3), Note = "x", Role = "Engineer" },
    ];

    protected static List<CanvasGridColumn<CanvasRow>> BasicColumns() =>
    [
        new() { Id = "id", Title = "ID", Value = r => r.Id, Type = ColumnDataType.Number, Width = "56px", Sortable = true, Resizable = true, ExcludeFromCellSelection = true },
        new() { Id = "name", Title = "Name", Value = r => r.Name, Width = "180px", Sortable = true, Filterable = true, Editable = true, FilterDebounceMs = 0, SetValue = (r, v) => r.Name = v is string s ? s : "" },
        new() { Id = "amount", Title = "Amount", Value = r => r.Amount, Type = ColumnDataType.Number, Format = "N2", Sortable = true, Filterable = true, Editable = true, FilterDebounceMs = 0, SetValue = (r, v) => r.Amount = v is decimal d ? d : 0m },
        new() { Id = "note", Title = "Note", Value = r => r.Note, NullText = "(null)", Editable = true, Width = "120px", SetValue = (r, v) => r.Note = v is string s ? s : null },
    ];

    protected static string[] NamesInWindow(FlareCanvasDataGrid<CanvasRow> grid)
    {
        var count = grid.RowCount;
        return grid.RequestCanvasWindow(0, count, 1, 1).Result;
    }

    protected static string[] IdsAndNames(FlareCanvasDataGrid<CanvasRow> grid)
    {
        var count = grid.RowCount;
        var ids = grid.RequestCanvasWindow(0, count, 0, 1).Result;
        var names = grid.RequestCanvasWindow(0, count, 1, 1).Result;
        var result = new string[count];
        for (var i = 0; i < count; i++) result[i] = ids[i] + ":" + names[i];
        return result;
    }

    protected IRenderedComponent<FlareCanvasDataGrid<CanvasRow>> RenderGrid(
        CanvasRow[]? rows = null,
        List<CanvasGridColumn<CanvasRow>>? columns = null,
        Action<ComponentParameterCollectionBuilder<FlareCanvasDataGrid<CanvasRow>>>? configure = null)
    {
        return Render<FlareCanvasDataGrid<CanvasRow>>(parameters =>
        {
            parameters.Add(p => p.Items, rows ?? SampleRows());
            parameters.Add(p => p.ColumnDefinitions, columns ?? BasicColumns());
            configure?.Invoke(parameters);
        });
    }
}
