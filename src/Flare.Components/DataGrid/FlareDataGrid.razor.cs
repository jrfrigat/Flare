using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.JSInterop;

namespace Flare.Components;

// Core code-behind for FlareDataGrid: parameters, fields, lifecycle, data loading (provider/
// infinite/virtual), the sort/filter/page pipeline entry points, public imperative API, the
// aggregate footer and selection helpers. Feature areas live in sibling partials
// (.Filtering, .Grouping, .Editing, .Bands, .Composite, .Reorder, .Tree). Only the two
// razor-template render helpers remain in FlareDataGrid.razor.
// Columns are bound to the row type by property name (sorting, filtering, the queryable provider), so a trimmed app
// keeps its public properties and fields.
public partial class FlareDataGrid<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields)] TItem>
{

    /// <summary>Used only by <see cref="DataGridPresentation.Auto"/> to measure the grid's own width.</summary>
    [Inject] private IBrowserViewportService Viewport { get; set; } = default!;

    /// <summary>Current grid state as an immutable snapshot. Updated on every state change.</summary>
    public DataGridState<TItem> CurrentState => BuildCurrentState();

    /// <summary>The grid's root CSS class.</summary>
    protected override string ComponentCssClass => Css.Classes.DataGrid.Root;


    // Virtual is a three-state opt-in: true always recycles, false never does, null (the default) lets
    // the grid decide. Deciding is only safe because recycling no longer changes anything but the number
    // of rows in the DOM - and it is only USEFUL under two conditions.
    //
    // A height, because Virtualize derives its window from a scroll container: an unbounded grid's
    // container has no scrollable extent, so the window is computed once, comes out tiny and never
    // grows. A default-fill grid's parent is not knowable here, so only a written Height or FillHeight
    // turns this on; a large default-fill grid asks for Virtual explicitly.
    //
    // An in-memory source, because the total is what the decision is made from. A provider reports its
    // total only after a load, so an auto decision would fetch the whole set once, discover it is large,
    // switch to windowed fetching and throw the first fetch away. With a provider, Virtual stays a
    // decision the page makes.
    private const int AutoVirtualizeThreshold = 500;
    private bool _effectiveVirtual => Virtual ?? (_provider is null && (_hasHeight || FillHeight) && _pageItems.Count > AutoVirtualizeThreshold);
    private bool _effectiveInfiniteScroll => InfiniteScroll;
    private string? _effectiveHeight => Height;
    // Virtualize rejects a non-positive ItemSize. An explicit ItemSize wins; otherwise the
    // default matches the theme row-height token the stylesheet applies at the active size and density,
    // so the virtual window and scroll extent agree with the rows actually drawn. Xs/Sm rows stay
    // content-sized, and an unreadable token falls back to a fixed estimate.
    private const float FallbackVirtualItemSize = 48f;
    private const float DenseFallbackVirtualItemSize = 28f;
    private const int DefaultOverscanCount = 20;
    private const int DenseOverscanCount = 10;
    private float _effectiveVirtualItemSize => ItemSize > 0 ? ItemSize.Value : DefaultVirtualItemSize;
    private float DefaultVirtualItemSize
    {
        get
        {
            if (EffectiveSize is FlareSize.Xs or FlareSize.Sm)
            {
                if (ReadContentRowHeightPx(EffectiveSize.Value) is { } contentHeight) return contentHeight;
            }
            else
            {
                // The stylesheet applies the row-height tokens at Md and above.
                var token = _effectiveDense ? Css.Tokens.DataGridField.RowHeightDense : Css.Tokens.DataGridField.RowHeight;
                if (ReadRowHeightPx(token) is { } height) return height;
            }
            return _effectiveDense ? DenseFallbackVirtualItemSize : FallbackVirtualItemSize;
        }
    }

    // Xs/Sm rows are content-sized: the cell line-height, vertical padding on both sides and the bottom border.
    // Dense padding applies at every size, matching the dense cell rule in the stylesheet.
    private float? ReadContentRowHeightPx(FlareSize size)
    {
        var lineHeight = ReadRowHeightPx(size == FlareSize.Xs
            ? Css.Tokens.TableField.CellXsHeight
            : Css.Tokens.TableField.CellSmHeight);
        var padding = ReadRowHeightPx(_effectiveDense
            ? Css.Tokens.TableField.CellPaddingVDense
            : size == FlareSize.Xs
                ? Css.Tokens.TableField.CellPaddingVXs
                : Css.Tokens.TableField.CellPaddingVSm);
        if (lineHeight is not { } lh || padding is not { } pv) return null;
        var border = ReadRowHeightPx(Css.Tokens.Border.Width) ?? 0f;
        var total = lh + 2f * pv + border;
        return float.IsFinite(total) && total > 0 ? total : null;
    }

    private int _effectiveOverscanCount => OverscanCount > 0 ? OverscanCount.Value
        : _effectiveDense ? DenseOverscanCount : DefaultOverscanCount;

    private float? ReadRowHeightPx(string token, int depth = 0)
    {
        var raw = ReadTokenRaw(token);
        if (string.IsNullOrWhiteSpace(raw)) return null;
        raw = raw.Trim();
        if (depth < 4 && raw.StartsWith("var(", StringComparison.Ordinal) && raw.EndsWith(')'))
        {
            var reference = raw[4..^1].Trim();
            var comma = reference.IndexOf(',');
            if (comma >= 0) reference = reference[..comma].Trim();
            return reference.StartsWith("--", StringComparison.Ordinal)
                ? ReadRowHeightPx(reference, depth + 1)
                : null;
        }

        var scale = 1d;
        if (raw.EndsWith("px", StringComparison.OrdinalIgnoreCase))
        {
            raw = raw[..^2].Trim();
        }
        else if (raw.EndsWith("rem", StringComparison.OrdinalIgnoreCase))
        {
            raw = raw[..^3].Trim();
            scale = 16d;
        }

        if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            || !(value > 0) || !double.IsFinite(value))
            return null;
        var px = value * scale;
        return px is > 0 and <= float.MaxValue ? (float)px : null;
    }

    // Skeleton rows stand in for the page that is loading, so a skeleton grid keeps the height the
    // data page will have. A page size beyond 50 is capped: a thousand placeholders is not a useful
    // loading state, and a grid that large is already a different problem.
    private int _skeletonRowCount => _effectivePageSize > 0 ? Math.Min(_effectivePageSize, 50) : 5;

    private bool _effectiveStriped => Striped;
    private bool _effectiveHoverable => Hoverable;
    private bool _effectiveDense => Dense;
    // Runtime quick-filter text set by FlareDataGridQuickFilter (a global search box).
    private string? _quickFilterText;

    // The effective quick filter: the QuickFilter parameter AND a global text-contains predicate over
    // the visible data columns (when a quick-filter search is active). Client-side only.
    private Func<TItem, bool>? _effectiveQuickFilter
    {
        get
        {
            var textPredicate = BuildQuickTextPredicate(_quickFilterText);
            if (QuickFilter is null) return textPredicate;
            if (textPredicate is null) return QuickFilter;
            return item => QuickFilter(item) && textPredicate(item);
        }
    }

    private readonly struct QuickTextColumn(IDataGridColumnValue<TItem>? accessor, Func<TItem, object?>? selector)
    {
        public IDataGridColumnValue<TItem>? Accessor { get; } = accessor;
        public Func<TItem, object?>? Selector { get; } = selector;
    }

    private Func<TItem, bool>? BuildQuickTextPredicate(string? text)
    {
        if (string.IsNullOrEmpty(text)) return null;
        var needle = text;
        var count = 0;
        foreach (var c in _gridColumns)
            if (!_hiddenColumns.Contains(c.Key) && (c.Value is not null || c.ValueAccessor is not null)) count++;
        if (count == 0) return static _ => false;

        var columns = new QuickTextColumn[count];
        var index = 0;
        foreach (var c in _gridColumns)
        {
            if (_hiddenColumns.Contains(c.Key)) continue;
            if (c.Value is { } selector) columns[index++] = new(null, selector);
            else if (c.ValueAccessor is { } accessor) columns[index++] = new(accessor, null);
        }

        return item =>
        {
            for (var i = 0; i < columns.Length; i++)
            {
                var column = columns[i];
                if (column.Accessor is { } accessor)
                {
                    if (accessor.ContainsText(item, needle)) return true;
                }
                else if ((column.Selector!(item)?.ToString() ?? "").Contains(needle, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        };
    }

    // Cache enumeration count to avoid double-enumeration on each render cycle.
    private int? _itemsCount;

    // The data inputs the client pipeline was last built from. A parameter set that repeats them keeps
    // the sorted projection, the distinct-value cache and the announced row count instead of dropping
    // them and running the whole filter/sort pipeline again.
    private IEnumerable<TItem>? _itemsSeen;
    private IQueryable<TItem>? _queryableSeen;
    private Func<TItem, bool>? _quickFilterSeen;
    private DataGridTreeConfig<TItem>? _treeSeen;
    private int? _itemsCountSeen;
    private bool _dataInputsSeen;
    private IEnumerable<DataGridColumn<TItem>>? _columnDefinitionsSeen;
    // Infinite scroll takes precedence over the known-total virtual window.
    private bool _infiniteMode => _effectiveInfiniteScroll && _provider is not null;
    private bool _shouldVirtualize => _effectiveVirtual;
    // Paging is a page size, not a mode: a positive size pages, zero puts every row on one page.
    // Virtualization is orthogonal to it - it recycles the rows of whatever set it is given, and that
    // set is the page when there is one. Infinite scroll is the exception, because "load the next page
    // when you reach the bottom" IS a paging strategy and cannot coexist with a pager.
    private bool _paged => _effectivePageSize > 0 && !_infiniteMode;
    // A provider is paged by its own contract, so "no pager" has to be said in the request: an unpaged
    // grid asks for the whole set at once rather than silently showing page one with no way to
    // reach page two.
    private int _requestPageSize => _paged ? _effectivePageSize : int.MaxValue;
    // Infinite scroll reads PageSize as a CHUNK size, which is not the same question as "how many rows
    // are on a page" - and zero is a real answer to the second one ("do not page") while being no
    // answer at all to the first: a chunk of zero asks the provider for nothing and never reaches the
    // short chunk that ends the accumulation. So the chunk has a size of its own when none was given.
    private const int DefaultInfiniteChunkSize = 50;
    private int _infiniteChunkSize => _effectivePageSize > 0 ? _effectivePageSize : DefaultInfiniteChunkSize;
    // Row number of the first rendered row, for aria-rowindex. An unpaged grid renders the whole set,
    // so there is no page to offset by - and multiplying by the request size would overflow.
    private int _rowIndexOffset => _paged ? _page * _effectivePageSize : 0;

    // Dim the table only for the overlay indicators; ProgressLine/Skeleton keep the table at full opacity.
    private bool _dimTable => _loading &&
        (LoadingIndicator == DataGridLoadingIndicator.Spinner || LoadingIndicator == DataGridLoadingIndicator.Text);

    // Inline editing is on when explicitly enabled, EditMode is Inline/Cell, or when any column opts in via Editable.
    private bool _inlineEditEnabled => EditMode != DataGridEditMode.None || _gridColumns.Any(c => c.Editable);
    private bool _cellEditMode => EditMode == DataGridEditMode.Cell;
    private bool _editActionsColumn => _inlineEditEnabled && !_cellEditMode;

    private string? _striped => _effectiveStriped ? Css.Classes.DataGrid.Striped : null;
    private string? _hoverable => _effectiveHoverable ? Css.Classes.DataGrid.Hoverable : null;
    private string? _dense => _effectiveDense ? Css.Classes.DataGrid.Dense : null;
    // The grid is a size container: the scope it publishes lets every control inside inherit the step,
    // while the table class selects the matching density and typography tokens.
    [CascadingParameter] private IFlareSizeContext? SizeContext { get; set; }
    private FlareSize? EffectiveSize => Size ?? FlareSizeResolver.Find(SizeContext);
    private FlareSize ChromeSize => EffectiveSize ?? FlareSize.Sm;
    private FlareSize TinySize => EffectiveSize ?? FlareSize.Xs;
    private FlareSize EditorSize => EffectiveSize ?? FlareSize.Xs;
    private string _tableSizeClass => EffectiveSize switch
    {
        FlareSize.Xs => Css.Classes.Table.SizeXs,
        FlareSize.Sm => Css.Classes.Table.SizeSm,
        FlareSize.Lg => Css.Classes.Table.SizeLg,
        FlareSize.Xl => Css.Classes.Table.SizeXl,
        // Md is the default and names itself, so a size-aware stylesheet can reach the default step
        // instead of having to exclude every other one.
        _ => Css.Classes.Table.SizeMd,
    };
    private string? _bordered => Bordered ? Css.Classes.DataGrid.Bordered : null;
    // Filling is the default: a grid without a written Height spends the height its box gives it. The
    // grid's own modifier carries the whole default (a content flex basis plus block-size, see
    // datagrid.css); only FillHeight adds the shared zero-basis class, because that is what its
    // callers already get and the two bases behave differently in an auto-height flex parent.
    private string? _fill => !_fillsHeight || DeclaresOwnHeight(Style)
        ? null
        : FillHeight
            ? $"{Css.Classes.Fill.Root} {Css.Classes.DataGrid.Fill}"
            : Css.Classes.DataGrid.Fill;

    // Stable render key for a row (RowKey selector, else the item reference).
    private object _rowKey(TItem item) => RowKey?.Invoke(item) ?? item!;

    // Tri-state select-all over the current page: true=all, false=none, null=some (indeterminate).
    private bool? _selectAllState
    {
        get
        {
            int total = 0, selected = 0;
            foreach (var i in _pageItems) { total++; if (_selection.Contains(i)) selected++; }
            if (total == 0 || selected == 0) return false;
            return selected == total ? true : null;
        }
    }

    private string _wrapperClass => StickyHeader
        ? $"{Css.Classes.DataGrid.Wrapper} {Css.Classes.DataGrid.WrapperStickyHead}"
        : Css.Classes.DataGrid.Wrapper;

    // An unset Height now means "fill what the box gives me", so the wording changed with the default.
    // A written length or a percentage is a height of the grid's own; "auto"/"none" is the explicit
    // opt-out and the grid grows with its rows while the page scrolls.
    private bool _heightOptOut => string.Equals(_effectiveHeight, "auto", StringComparison.OrdinalIgnoreCase)
        || string.Equals(_effectiveHeight, "none", StringComparison.OrdinalIgnoreCase);

    private bool _hasHeight => !FillHeight
        && !string.IsNullOrWhiteSpace(_effectiveHeight)
        && !_heightOptOut;

    private bool _fillsHeight => FillHeight || string.IsNullOrWhiteSpace(_effectiveHeight);

    // A percentage sizes the component; anything else caps it. The distinction is not cosmetic: a
    // percentage max-height against a content-sized parent computes to none, so a cap written in
    // percent is no cap at all - see datagrid.css.
    private bool _relativeHeight => _hasHeight && _effectiveHeight!.TrimEnd().EndsWith('%');

    private string? _bounded => _hasHeight && !_relativeHeight ? Css.Classes.DataGrid.Bounded : null;
    private string? _sized => _relativeHeight ? Css.Classes.DataGrid.Sized : null;

    // The height travels on the ROOT, so the toolbar and the pager are inside the budget the page asked
    // for and only the rows scroll.
    private string? _rootStyle => _hasHeight
        ? $"--_flare-datagrid-height:{_effectiveHeight};{Style}"
        : Style;

    private int _totalRows => _provider is not null ? _serverTotalCount : (Items?.Count() ?? 0);

    // Two public sources (declarative <FlareColumn>) projected into one
    // internal model so rendering/sorting/filtering have a single path.
    private readonly List<FlareColumnBase<TItem>> _columns = [];
    // Top-level header nodes (columns and bands). Ordered by DeclarationOrder for stable layout.
    private readonly List<FlareColumnBase> _headerNodes = [];
    // These read caches refreshed by RebuildGridColumns (structure changes only) - see Columns.cs.
    private List<FlareColumnBase> _orderedHeaderNodes => _orderedHeaderNodesCache;
    private bool _hasBands => _hasBandsCache;
    // Number of band-title rows above the leaf column header row.
    private int _bandRowCount => _bandRowCountCache;
    private int _totalHeaderRows => _bandRowCount + 1;
    private List<DataGridColumn<TItem>> _gridColumns = [];

    // Column reorder state (display order overlay by key; survives RebuildGridColumns).
    private readonly List<string> _columnOrder = [];
    // True while _columnOrder was restored from PersistStateKey: a column declared after the order
    // was stored then keeps its declared place beside the next listed column instead of moving to the end.
    private bool _columnOrderFromSaved;
    private readonly Dictionary<string, string> _filters = new();
    private SortDirection _sortDir = SortDirection.None;
    private int _page;
    private List<TItem>? _sortedCache;
    private int _serverTotalCount;
    private bool _loading;
    private ElementReference _tableRef;
    // Virtualize refs for RefreshDataAsync() calls
    private Virtualize<IndexedRow<TItem>>? _virtualizeProviderRef;
    private Virtualize<IndexedRow<TItem>>? _virtualizeClientRef;
    // A grouped grid virtualizes over render LINES - group headers and data rows in one list - so it
    // needs a ref of its own type.
    private Virtualize<IndexedRow<object>>? _virtualizeLineRef;
    // CancellationToken for async provider calls — cancelled on new request or dispose
    private CancellationTokenSource? _providerCts;
    // State persistence (localStorage)
    private DataGridPersistence<TItem>? _persistence;
    private bool _persistenceLoaded;
    // Widths the user dragged, by column key; they override the declared Width and persist with the state.
    private readonly Dictionary<string, ColumnWidthOverride> _columnWidths = new(StringComparer.Ordinal);
    private DotNetObjectReference<FlareDataGrid<TItem>>? _resizeRef;
    // When any column is frozen the table must be allowed to exceed the wrapper width
    // (so it scrolls horizontally and the sticky columns have something to pin over). A frozen
    // leading row header is the first sticky column in each row, so frozen data columns stack after it.
    private bool _hasFrozen => (_hasRowHeader && RowHeaderFrozen)
        || _gridColumns.Any(c => c.Frozen || c.FrozenRight);
    private bool _hasRowHeader => RowHeaderTemplate is not null;
    private bool _rowHeaderSeen;
    private string? _rowHeaderWidthSeen;
    private bool _rowHeaderFrozenSeen;
    private string? _rowHeaderCellClassCache;
    private string RowHeaderCellClass => _rowHeaderCellClassCache ??= string.Concat(
        Css.Classes.DataGrid.Td, " ", Css.Classes.DataGrid.RowHeader,
        RowHeaderFrozen ? " " + Css.Classes.DataGrid.TdFrozen : string.Empty);
    // Last layout signature pushed to JS (resize handles / frozen offsets), to skip redundant interop.
    private string? _lastSyncedLayout;

    private ElementReference _wrapperRef;
    // The Auto presentation watches the grid's own width, not the viewport: a grid in a narrow
    // panel must stack even on a wide screen. The subscription exists only while Auto is selected.
    private IAsyncDisposable? _presentationWatch;
    private double? _observedWidth;
    private bool _stacked;
    private ElementReference _infiniteSentinel;
    private ElementReference _infiniteObservedSentinel;
    private string? _infiniteObservedSentinelId;
    private DotNetObjectReference<FlareDataGrid<TItem>>? _infiniteRef;
    private bool _infiniteObserverReady;
    private int _infinitePage;
    private bool _infiniteHasMore = true;
    private bool _infiniteLoading;
    private HashSet<TItem> _selection = [];
    private readonly List<(DataGridColumn<TItem> Column, SortDirection Direction)> _sortStack = [];
    private int _focusRow = -1;
    private int _focusCol = -1;
    // Keyed by the ROW, not by its position: a row index stops meaning anything the moment the grid is
    // sorted, filtered or paged - the wrong row opens - and means less than nothing in a recycled window.
    private readonly HashSet<object> _expandedRows = new();

    // Pinned (always-visible, unsorted/unfiltered/unpaged) rows.
    private IReadOnlyList<TItem> _pinnedTop => PinnedTopRows ?? [];
    private IReadOnlyList<TItem> _pinnedBottom => PinnedBottomRows ?? [];

    // Active group-by keys (server contract), populated from the effective grouping levels.
    private readonly List<string> _groupKeys = [];

    // Grouping state (Phase B). Collapsed group paths and the flattened render lines
    // (each line is either a GroupLine header or a boxed TItem data row).
    private readonly HashSet<string> _collapsedGroups = new(StringComparer.Ordinal);
    private List<object> _groupedLines = [];
    private List<int> _groupedRowOrdinals = [];

    /// <summary>One group-header render line: a stable path, display text, nesting level, row count
    /// and the per-group aggregate (title, formatted-value) pairs.</summary>
    private sealed record GroupLine(
        string Path,
        string Display,
        int Level,
        int Count,
        IReadOnlyList<(string Title, string Value)> Aggregates,
        RenderFragment? HeaderTemplate = null);

    // Grouping levels registered by <DataGridGroup> children (outermost first).
    private readonly List<DataGridGroup<TItem>> _groupComponents = [];
    private IReadOnlyList<DataGridGroup<TItem>> _effectiveGroups => _groupComponents;

    private bool _treeMode => Tree is not null;

    private readonly HashSet<string> _hiddenColumns = [];

    private TItem? _editingItem;
    private readonly Dictionary<string, string> _editValues = new();

    // Batch edit state. TItem is unconstrained, but rows are always non-null in practice, so these
    // collections key on TItem safely (CS8714 suppressed locally).
#pragma warning disable CS8714
    private readonly HashSet<TItem> _batchEditingItems = new();
    private readonly Dictionary<TItem, Dictionary<string, string>> _batchEditValues = new();
#pragma warning restore CS8714

    private int _currentPageSize;
    private bool _pageSizeInitialized;
    private int _parametersVersion;
    // The PageSize parameter seen on the previous set, so a later explicit change wins over a restored size.
    private int? _pageSizeParameterSeen;


}
