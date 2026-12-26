using System.Diagnostics.CodeAnalysis;
using Flare.Components.Canvas.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components;

// Lifecycle, state and JS sync for FlareCanvasDataGrid. Data, sorting, filtering, editing and copy
// live in FlareCanvasDataGrid.Data.cs. The renderer owns drawing and input; .NET owns the rows,
// the pipeline and the formatting, and answers window requests one visible slice at a time.
// Columns are bound to the row type by property name (sorting and filtering), so a trimmed app keeps
// its public properties and fields.
public partial class FlareCanvasDataGrid<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields)] TItem> : FlareContainerBase
{
    [Inject] private ICanvasDataGridJsService GridJs { get; set; } = default!;
    [Inject] private IFlareClipboard Clipboard { get; set; } = default!;
    [CascadingParameter] private IFlareSizeContext? SizeContext { get; set; }

    private ElementReference _hostRef;
    private DotNetObjectReference<FlareCanvasDataGrid<TItem>>? _dotNetRef;
    private readonly string _activeCellId = "flare-cgd-active-" + Guid.NewGuid().ToString("N");

    private List<CanvasGridColumn<TItem>> _gridColumns = [];
    private readonly List<int> _filterIndices = [];
    private IReadOnlyList<CanvasGridColumn<TItem>>? _columnsSource;
    private object? _itemsSource;
    private int _itemsCount = -1;

    private bool _attached;
    private bool _columnsDirty = true;
    private bool _sortsDirty = true;
    private bool _rowsDirty = true;
    private bool _pendingResetScroll;
    private int _revision;
    private int _lastRowCount;
    private bool _disposed;

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.CanvasDataGrid.Root;

    private FlareSize? EffectiveSize => Size ?? FlareSizeResolver.Find(SizeContext);
    private FlareSize ChromeSize => EffectiveSize ?? FlareSize.Sm;

    private string _tableSizeClass => EffectiveSize switch
    {
        FlareSize.Xs => Css.Classes.Table.SizeXs,
        FlareSize.Sm => Css.Classes.Table.SizeSm,
        FlareSize.Lg => Css.Classes.Table.SizeLg,
        FlareSize.Xl => Css.Classes.Table.SizeXl,
        _ => Css.Classes.Table.SizeMd,
    };

    private string _probeModifiers => JoinClasses(
        Striped ? Css.Classes.DataGrid.Striped : null,
        Hoverable ? Css.Classes.DataGrid.Hoverable : null,
        Dense ? Css.Classes.DataGrid.Dense : null,
        Bordered ? Css.Classes.DataGrid.Bordered : null);

    private static string JoinClasses(string? a, string? b, string? c, string? d)
    {
        var parts = 0;
        if (a is not null) parts++;
        if (b is not null) parts++;
        if (c is not null) parts++;
        if (d is not null) parts++;
        if (parts == 0) return string.Empty;
        var builder = new System.Text.StringBuilder();
        Append(a, builder);
        Append(b, builder);
        Append(c, builder);
        Append(d, builder);
        return builder.ToString();

        static void Append(string? value, System.Text.StringBuilder sb)
        {
            if (value is null) return;
            if (sb.Length > 0) sb.Append(' ');
            sb.Append(value);
        }
    }

    // A written length or a percentage is a height of the component's own; "auto"/"none" opt out and
    // leave it to spend what its box gives it, like the DOM grid.
    private bool _heightOptOut => string.Equals(Height, "auto", StringComparison.OrdinalIgnoreCase)
        || string.Equals(Height, "none", StringComparison.OrdinalIgnoreCase);

    private bool _hasHeight => !FillHeight && !string.IsNullOrWhiteSpace(Height) && !_heightOptOut;
    private bool _fillsHeight => FillHeight || string.IsNullOrWhiteSpace(Height);
    private bool _relativeHeight => _hasHeight && Height!.TrimEnd().EndsWith('%');

    private string? _fillModifier => !_fillsHeight || DeclaresHeight(Style)
        ? null
        : FillHeight
            ? $"{Css.Classes.Fill.Root} {Css.Classes.CanvasDataGrid.Fill}"
            : Css.Classes.CanvasDataGrid.Fill;

    private string? _bounded => _hasHeight && !_relativeHeight ? Css.Classes.CanvasDataGrid.Bounded : null;
    private string? _sized => _relativeHeight ? Css.Classes.CanvasDataGrid.Sized : null;
    private string? _rootStyle => _hasHeight ? $"--_flare-canvas-grid-height:{Height};{Style}" : Style;
    private string _rootClass => BuildCssClass(_fillModifier, _bounded, _sized);

    // FlareContainerBase keeps this check internal to the core assembly; the canvas package repeats the
    // few lines because a package outside Flare.Components cannot see it.
    private static bool DeclaresHeight(string? style)
    {
        if (string.IsNullOrWhiteSpace(style)) return false;
        foreach (var declaration in style.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var colon = declaration.IndexOf(':');
            if (colon < 0) continue;
            var property = declaration.AsSpan(0, colon).Trim();
            if (property.Equals("height", StringComparison.OrdinalIgnoreCase)
                || property.Equals("block-size", StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        EnsureColumns();
        TrackItems();
    }

    // The column source is reference-compared: a caller that changes a column builds a new list. Frozen
    // columns move to the front in declaration order so every column index the renderer, the filter
    // strip and the sort state use agrees with the drawing order.
    private void EnsureColumns()
    {
        var source = Columns;
        if (ReferenceEquals(source, _columnsSource)) return;
        _columnsSource = source;
        _gridColumns.Clear();
        if (source is not null)
        {
            for (var i = 0; i < source.Count; i++)
                if (source[i].Frozen) _gridColumns.Add(source[i]);
            for (var i = 0; i < source.Count; i++)
                if (!source[i].Frozen) _gridColumns.Add(source[i]);
        }

        _filterIndices.Clear();
        for (var i = 0; i < _gridColumns.Count; i++)
            if (_gridColumns[i].Filterable) _filterIndices.Add(i);

        if (!RemoveMissingColumnState())
        {
            // The sort stack only lost entries that no longer exist; the renderer still needs the new list.
        }

        _typeCache.Clear();
        _alignCache.Clear();
        _strategies = null;
        _rowsCache = null;
        _columnsDirty = true;
        _sortsDirty = true;
        _rowsDirty = true;
        _revision++;
    }

    private void TrackItems()
    {
        var source = Items;
        var count = source switch
        {
            ICollection<TItem> collection => collection.Count,
            IReadOnlyCollection<TItem> readOnly => readOnly.Count,
            _ => -1,
        };
        if (ReferenceEquals(source, _itemsSource) && count == _itemsCount) return;
        _itemsSource = source;
        _itemsCount = count;
        _typeCache.Clear();
        _alignCache.Clear();
        _strategies = null;
        _rowsCache = null;
        _rowsDirty = true;
        _revision++;
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_disposed) return;
        if (firstRender || !_attached)
        {
            _dotNetRef ??= DotNetObjectReference.Create(this);
            await GridJs.AttachAsync(_hostRef, _dotNetRef, RowCount,
                FlareIcons.ArrowUpward.Data, FlareIcons.ArrowDownward.Data, Math.Max(0, RowOverscan));
            _attached = true;
            _columnsDirty = true;
            _sortsDirty = true;
            _rowsDirty = true;
        }

        if (_columnsDirty)
        {
            _columnsDirty = false;
            await PushColumnsAsync();
        }
        if (_sortsDirty)
        {
            _sortsDirty = false;
            await PushSortsAsync();
        }
        if (_rowsDirty)
        {
            _rowsDirty = false;
            var reset = _pendingResetScroll;
            _pendingResetScroll = false;
            _lastRowCount = RowCount;
            await GridJs.SetRowsAsync(_hostRef, _lastRowCount, _revision, reset);
        }
        else if (RowCount != _lastRowCount)
        {
            _lastRowCount = RowCount;
            await GridJs.SetRowsAsync(_hostRef, _lastRowCount, _revision, _pendingResetScroll);
            _pendingResetScroll = false;
        }

        // Cheap when nothing changed: the renderer only re-reads the probe and redraws when a value moved.
        await GridJs.RefreshThemeAsync(_hostRef);
    }

    private async Task PushColumnsAsync()
    {
        var count = _gridColumns.Count;
        var keys = new string[count];
        var titles = new string[count];
        var widths = new double[count];
        var aligns = new string[count];
        var frozen = new bool[count];
        var resizable = new bool[count];
        var sortable = new bool[count];
        var editable = new bool[count];
        var selectable = new bool[count];
        for (var i = 0; i < count; i++)
        {
            var column = _gridColumns[i];
            keys[i] = column.Key;
            titles[i] = column.Title;
            widths[i] = column.Width is { } w && w > 0 && double.IsFinite(w) ? w : 0d;
            aligns[i] = AlignKeyword(column);
            frozen[i] = column.Frozen;
            resizable[i] = column.Resizable;
            sortable[i] = column.Sortable;
            editable[i] = column.Editable;
            selectable[i] = !column.ExcludeFromCellSelection;
        }
        await GridJs.SetColumnsAsync(_hostRef, keys, titles, widths, aligns, frozen, resizable, sortable, editable, selectable);
    }

    private async Task PushSortsAsync()
    {
        var count = _sorts.Count;
        var columns = new int[count];
        var descending = new bool[count];
        var used = 0;
        foreach (var (column, direction) in _sorts)
        {
            var index = _gridColumns.IndexOf(column);
            if (index < 0) continue;
            columns[used] = index;
            descending[used] = direction == SortDirection.Descending;
            used++;
        }
        if (used != count)
        {
            Array.Resize(ref columns, used);
            Array.Resize(ref descending, used);
        }
        await GridJs.SetSortAsync(_hostRef, columns, descending);
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;
        if (_attached)
        {
            _attached = false;
            await GridJs.DetachAsync(_hostRef);
        }
        _dotNetRef?.Dispose();
        _dotNetRef = null;
    }
}
