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

    private DataGridLoadingIndicator _effectiveLoadingIndicator => LoadingIndicator;
    private string? _effectiveLoadingText => LoadingText;

    private bool _effectiveInlineEdit => EditMode != DataGridEditMode.None;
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
    private List<FlareColumnBand> _topBands => _topBandsCache;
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

    private readonly HashSet<TItem> _expandedItems = new();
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

    /// <summary>Recomputes derived column/row state when parameters change.</summary>
    protected override void OnParametersSet()
    {
        _parametersVersion++;
        if (!CellSelection) _allCellRowCount = 0;
        SyncContext();
        UpdatePresentationMode();
        var expandedChanged = SyncExpandedItems();
        // Client (in-memory) mode recomputes only when a data input really changed: another source
        // reference, another count, quick filter or tree configuration. A parent render that repeats
        // the same inputs keeps the projection and the distinct-value cache. Provider modes manage the
        // cache via their load methods (and infinite scroll accumulates across pages).
        var itemCount = Items is ICollection<TItem> collection ? collection.Count : (int?)null;
        var previousItems = _itemsSeen;
        var dataChanged = !_dataInputsSeen
            || !ReferenceEquals(Items, previousItems)
            || !ReferenceEquals(Queryable, _queryableSeen)
            || !ReferenceEquals(QuickFilter, _quickFilterSeen)
            || !ReferenceEquals(Tree, _treeSeen)
            || expandedChanged
            || itemCount != _itemsCountSeen;
        var appendOnly = _provider is null && dataChanged && !expandedChanged
            && ReferenceEquals(Queryable, _queryableSeen)
            && ReferenceEquals(QuickFilter, _quickFilterSeen)
            && ReferenceEquals(Tree, _treeSeen)
            && !ReferenceEquals(Items, previousItems)
            && IsVirtualWindowAppendOnly(previousItems, Items);
        _dataInputsSeen = true;
        _itemsSeen = Items;
        _queryableSeen = Queryable;
        _quickFilterSeen = QuickFilter;
        _treeSeen = Tree;
        _itemsCountSeen = itemCount;
        if (_provider is null && dataChanged)
        {
            InvalidateData(resetVirtualWindow: !appendOnly);
            FollowResultCount();
        }
        _selection = SelectedItems ?? _selection;
        // Controlled column order: sync the internal overlay when the parameter differs. A controlled
        // order is explicit, so it keeps the documented rule (unlisted columns go to the end) even when
        // it repeats a restored saved order.
        if (ColumnOrder is not null)
        {
            if (_columnOrderFromSaved)
            {
                _columnOrderFromSaved = false;
                MarkColumnsDirty();
            }
            if (!ColumnOrder.SequenceEqual(_columnOrder))
            {
                _columnOrder.Clear();
                _columnOrder.AddRange(ColumnOrder);
                MarkColumnsDirty();
            }
        }
        // Controlled column visibility: mirror the parameter into the internal hidden set.
        if (HiddenColumns is not null && !_hiddenColumns.SetEquals(HiddenColumns))
        {
            _hiddenColumns.Clear();
            foreach (var key in HiddenColumns) _hiddenColumns.Add(key);
            MarkColumnsDirty();
        }
        // The row-header slot takes part in the column count, width cache and layout signature, so
        // enabling it, its width or its frozen state rebuilds those caches once.
        var hasRowHeader = RowHeaderTemplate is not null;
        if (hasRowHeader != _rowHeaderSeen || RowHeaderWidth != _rowHeaderWidthSeen
            || RowHeaderFrozen != _rowHeaderFrozenSeen)
        {
            _rowHeaderSeen = hasRowHeader;
            _rowHeaderWidthSeen = RowHeaderWidth;
            _rowHeaderFrozenSeen = RowHeaderFrozen;
            _rowHeaderCellClassCache = null;
            MarkColumnsDirty();
        }
        // A FlareColumn reports its own parameter changes; the grid only watches the definitions it
        // owns and the controlled order/visibility above. A parameter set that changes nothing leaves
        // the projection alone.
        if (!ReferenceEquals(ColumnDefinitions, _columnDefinitionsSeen))
        {
            _columnDefinitionsSeen = ColumnDefinitions;
            MarkColumnsDirty();
        }
        RebuildGroupKeys();
        if (!_pageSizeInitialized)
        {
            _currentPageSize = PageSize;
            _pageSizeInitialized = true;
        }
        else if (_pageSizeParameterSeen is { } seen && PageSize != seen)
        {
            // A host-supplied PageSize changed after load: it wins over the restored saved size.
            _currentPageSize = PageSize;
            _page = 0;
        }
        _pageSizeParameterSeen = PageSize;
        // Update item count used by virtualization threshold check.
        // Use ICollection.Count when available to avoid full enumeration.
        if (Items is ICollection<TItem> coll)
            _itemsCount = coll.Count;
        else if (Items is null)
            _itemsCount = 0;
        else
            _itemsCount = null; // unknown until Sorted() materialises the list
    }

    // Presentation is a pure function of the parameters and the last measured width. Stacked and Table
    // are unconditional; Auto stacks while the grid's own width is below the tier's lower bound.
    private void UpdatePresentationMode()
    {
        _stacked = Presentation switch
        {
            DataGridPresentation.Stacked => true,
            DataGridPresentation.Table => false,
            _ => _observedWidth is { } width && width < FlareBreakpoints.MinWidth(PresentationBreakpoint),
        };
    }

    private async Task EnsurePresentationWatchAsync()
    {
        if (Presentation != DataGridPresentation.Auto)
        {
            await DisposePresentationWatchAsync();
            return;
        }
        if (_presentationWatch is not null) return;
        try
        {
            _presentationWatch = await Viewport.ObserveElementAsync(
                _wrapperRef,
                OnWrapperResized,
                new ElementObserveOptions { DebounceMs = 100, FireImmediately = true });
        }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    private void OnWrapperResized(ElementBoundingRect rect)
    {
        _observedWidth = rect.Width;
        var stacked = Presentation == DataGridPresentation.Auto
            && rect.Width < FlareBreakpoints.MinWidth(PresentationBreakpoint);
        if (stacked == _stacked) return;
        _stacked = stacked;
        _ = InvokeAsync(StateHasChanged);
    }

    private async Task DisposePresentationWatchAsync()
    {
        var watch = _presentationWatch;
        _presentationWatch = null;
        if (watch is null) return;
        try { await watch.DisposeAsync(); }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    // Track whether the provider reference changed so we don't reload on every parent render.
    private Func<DataGridRequest, Task<DataGridResult<TItem>>>? _lastProvider;

    // The effective server-side provider: an explicit ItemsProvider, or one synthesized from
    // Queryable that runs DataGridQuery.Execute (the expression-tree translation). Cached so its
    // reference is stable for the provider-change check.
    private Func<DataGridRequest, Task<DataGridResult<TItem>>>? _queryProvider;
    private Func<DataGridRequest, Task<DataGridResult<TItem>>>? _provider
        => ItemsProvider ?? (Queryable is not null ? (_queryProvider ??= ExecuteQueryableAsync) : null);

    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Queryable is an opt-in dynamic LINQ path; NativeAOT users use ItemsProvider.")]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Queryable is an opt-in dynamic LINQ path; row members are annotated on DataGridQuery.")]
    private Task<DataGridResult<TItem>> ExecuteQueryableAsync(DataGridRequest req)
        => Task.FromResult(DataGridQuery.Execute(Queryable!, req));

    // Virtual + provider mode loads windows on scroll through the Virtualize component instead.
    private bool _virtualProvider => _shouldVirtualize && _provider is not null;

    private IQueryable<TItem>? _lastQueryable;

    /// <summary>Reloads server-side data when data-bound parameters change.</summary>
    protected override async Task OnParametersSetAsync()
    {
        // Reload when the effective provider, or the Queryable source behind it, changes - and not in
        // virtual+provider mode (there the Virtualize scroller requests windows on demand).
        var queryableChanged = !ReferenceEquals(Queryable, _lastQueryable);
        _lastQueryable = Queryable;
        // Compare by delegate value (target + method), not reference: an `ItemsProvider="@x.Method"`
        // method group yields a fresh delegate instance on every parent render, so ReferenceEquals
        // would treat the provider as "changed" each render and reload (cancelling the in-flight load)
        // on every unrelated re-render.
        if (_provider is not null && !_virtualProvider
            && (!Equals(_provider, _lastProvider) || queryableChanged))
        {
            _lastProvider = _provider;
            InvalidateData();
            await LoadFromProviderAsync();
        }
    }

    // Virtualize ItemsProvider: maps a windowed (StartIndex/Count) request onto the user's
    // DataGridRequest/DataGridResult contract so rows load as the user scrolls.
    private async ValueTask<ItemsProviderResult<IndexedRow<TItem>>> ProvideVirtualItems(ItemsProviderRequest request)
    {
        if (_provider is null) return new ItemsProviderResult<IndexedRow<TItem>>([], 0);
        var sortKey = _sortStack.Count > 0 ? _sortStack[0].Column.Key : null;
        IReadOnlyDictionary<string, string>? activeFilters = _filters.Count > 0
            ? new Dictionary<string, string>(_filters)
            : null;
        // Two windows compose: the page the pager is on, and the window Virtualize wants inside it. The
        // request is the page's offset plus the window's, clipped to the end of the page - otherwise a
        // virtualized page two would fetch rows from the top of the set and the last page would fetch
        // past its own end.
        var pageOffset = _paged ? _page * _effectivePageSize : 0;
        var count = _paged
            ? Math.Clamp(_effectivePageSize - request.StartIndex, 0, request.Count)
            : request.Count;
        var req = new DataGridRequest(0, count, sortKey, _sortDir,
            StartIndex: pageOffset + request.StartIndex, Count: count, Filters: activeFilters)
        {
            Sorts = BuildSorts(),
            FilterModel = BuildFilters(),
            GroupKeys = [.. _groupKeys],
            FilterTree = _advancedTree,
            QuickFilter = _quickFilterText,
        };
        var result = await _provider!(req);
        // The pager needs the count of the whole set; Virtualize needs the count it can scroll through,
        // which is the page when there is one.
        _serverTotalCount = result.TotalCount;
        var scrollable = _paged
            ? Math.Clamp(result.TotalCount - pageOffset, 0, _effectivePageSize)
            : result.TotalCount;
        // Indices are page-relative, like the plain loop's; _rowIndexOffset adds the page back on.
        return new ItemsProviderResult<IndexedRow<TItem>>(
            result.Items.Select((item, i) => new IndexedRow<TItem>(request.StartIndex + i, item)),
            scrollable);
    }

    private void ToggleRowDetail(object rowKey)
    {
        if (!_expandedRows.Remove(rowKey))
            _expandedRows.Add(rowKey);
    }

    private async Task LoadFromProviderAsync()
    {
        if (_provider is null) return;
        _allCellRowCount = 0;
        // Virtual + provider: the mounted Virtualize renders the rows and asks for the window itself.
        // Calling the provider here as well would fill a cache nothing renders and leave the grid on
        // the old window, which is what a page change used to show.
        if (_virtualizeProviderRef is not null)
        {
            await RefreshVirtualProviderAsync();
            return;
        }
        // Infinite scroll: a (re)load resets the accumulation and fetches the first page.
        if (_infiniteMode)
        {
            ResetInfinite();
            await LoadNextPageAsync();
            return;
        }

        _providerCts?.Cancel();
        _providerCts?.Dispose();
        _providerCts = new CancellationTokenSource();
        var ct = _providerCts.Token;

        _loading = true;
        StateHasChanged();
        try
        {
            var sortKey = _sortStack.Count > 0 ? _sortStack[0].Column.Key : null;
            IReadOnlyDictionary<string, string>? activeFilters = _filters.Count > 0
                ? new Dictionary<string, string>(_filters)
                : null;
            var req = new DataGridRequest(_paged ? _page : 0, _requestPageSize, sortKey, _sortDir, Filters: activeFilters)
            {
                Sorts = BuildSorts(),
                FilterModel = BuildFilters(),
                GroupKeys = [.. _groupKeys],
                FilterTree = _advancedTree,
                QuickFilter = _quickFilterText,
            };
            var result = await _provider!(req);
            if (ct.IsCancellationRequested) return;
            _sortedCache = result.Items.ToList();
            _serverTotalCount = result.TotalCount;
        }
        catch (OperationCanceledException) { }
        finally
        {
            // Only the winning (non-superseded) load clears the loading flag and re-renders. A
            // superseded load leaves the state to the newer one. Re-rendering here is essential:
            // LoadFromProviderAsync is also invoked fire-and-forget and from timers, where the
            // framework does not auto-render on completion -- without this the data would load but
            // the grid would keep showing the skeleton until the next unrelated event.
            if (!ct.IsCancellationRequested)
            {
                _loading = false;
                await InvokeAsync(StateHasChanged);
            }
        }
    }


    private void ResetInfinite()
    {
        _sortedCache = [];
        _infinitePage = 0;
        _infiniteHasMore = true;
        _page = 0;
    }

    // Fetch the next page and append it to the accumulated rows. Stops when a short page is
    // returned or the reported total has been reached.
    private async Task LoadNextPageAsync()
    {
        if (_provider is null || _infiniteLoading || !_infiniteHasMore) return;

        _providerCts?.Cancel();
        _providerCts?.Dispose();
        _providerCts = new CancellationTokenSource();
        var ct = _providerCts.Token;

        _infiniteLoading = true;
        StateHasChanged();
        try
        {
            var sortKey = _sortStack.Count > 0 ? _sortStack[0].Column.Key : null;
            IReadOnlyDictionary<string, string>? activeFilters = _filters.Count > 0
                ? new Dictionary<string, string>(_filters)
                : null;
            var req = new DataGridRequest(_infinitePage, _infiniteChunkSize, sortKey, _sortDir, Filters: activeFilters)
            {
                Sorts = BuildSorts(),
                FilterModel = BuildFilters(),
                GroupKeys = [.. _groupKeys],
                FilterTree = _advancedTree,
                QuickFilter = _quickFilterText,
            };
            var result = await _provider!(req);
            if (ct.IsCancellationRequested) return;
            var items = result.Items.ToList();
            (_sortedCache ??= []).AddRange(items);
            _serverTotalCount = result.TotalCount;
            _infinitePage++;
            if (items.Count < _infiniteChunkSize || (result.TotalCount > 0 && _sortedCache.Count >= result.TotalCount))
                _infiniteHasMore = false;
        }
        catch (OperationCanceledException) { }
        finally
        {
            _infiniteLoading = false;
            StateHasChanged();
        }
    }

    /// <summary>Invoked from JS (IntersectionObserver) when the bottom sentinel becomes visible.</summary>
    [JSInvokable]
    public Task TriggerLoad() => LoadNextPageAsync();

    /// <summary>Performs the initial data load and persisted-state restore.</summary>
    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        if (!string.IsNullOrEmpty(PersistStateKey))
        {
            _persistence = new DataGridPersistence<TItem>(Storage, PersistStateKey);
            var saved = await _persistence.LoadAsync();
            if (saved is not null)
            {
                if (saved.Sorts is { Count: > 0 })
                {
                    foreach (var s in saved.Sorts)
                    {
                        var col = _gridColumns.FirstOrDefault(c => c.Key == s.Key);
                        if (col is not null && col.Sortable)
                        {
                            var dir = Enum.TryParse<SortDirection>(s.Direction, true, out var d) ? d : SortDirection.Ascending;
                            _sortStack.Add((col, dir));
                        }
                    }
                }
                if (saved.Filters is { Count: > 0 })
                {
                    foreach (var (k, v) in saved.Filters)
                        _filters[k] = v;
                }
                if (saved.ColumnOrder is { Count: > 0 })
                {
                    _columnOrder.Clear();
                    _columnOrder.AddRange(saved.ColumnOrder);
                    _columnOrderFromSaved = true;
                }
                if (saved.HiddenColumns is { Count: > 0 })
                {
                    foreach (var k in saved.HiddenColumns)
                        _hiddenColumns.Add(k);
                }
                if (saved.ColumnWidths is { Count: > 0 })
                {
                    _columnWidths.Clear();
                    foreach (var (key, width) in saved.ColumnWidths)
                    {
                        if (!string.IsNullOrEmpty(key) && double.IsFinite(width) && width > 0)
                            _columnWidths[key] = ColumnWidthOverride.FromPixels(width);
                    }
                }
                // Restore page size. Mark it initialized so OnParametersSet's default-page-size
                // step does not clobber the restored value (OnParametersSet runs after this).
                if (saved.PageSize > 0)
                {
                    _currentPageSize = saved.PageSize;
                    _pageSizeInitialized = true;
                }
                if (saved.Page > 0)
                    _page = saved.Page;
            }

            // Mark ready AFTER the initial load completes, regardless of whether saved state existed:
            // a brand-new grid with empty storage must still begin persisting the user's first change.
            // (The restore above mutates fields directly and never triggers a save, so enabling it here
            // does not re-persist the just-loaded state.)
            _persistenceLoaded = true;
        }
    }

    /// <summary>Always renders.</summary>
    // The sorted/filtered projection is no longer dropped here: it is cached until the data changes
    // rather than until the render ends (see SortedUnpaged in State.cs).
    protected override bool ShouldRender() => true;

    /// <summary>Wires up JS interop (sticky headers, observers) after the first render.</summary>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // The wrapper is a stable element across renders, so the Alt+wheel gesture is attached once.
        if (firstRender)
        {
            try { await Grid.InitHorizontalWheelAsync(_wrapperRef); }
            catch (InvalidOperationException) { }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }

        await EnsureGridShortcutsAsync();
        await EnsureCellInteractionsAsync();

        // Resize handles and frozen-column offsets only change with the column layout (set, order,
        // visibility, width), so sync them when the layout signature changes - not on every render.
        if (_layoutSignature != _lastSyncedLayout)
        {
            _lastSyncedLayout = _layoutSignature;
            if (_gridColumns.Any(c => c.Resizable))
            {
                _resizeRef ??= DotNetObjectReference.Create(this);
                try { await Grid.InitResizeHandlesAsync(_tableRef, _resizeRef); }
                catch (InvalidOperationException) { }
                catch (JSDisconnectedException) { }
                catch (JSException) { }
            }
            if (_hasFrozen)
            {
                try { await Grid.UpdateFrozenOffsetsAsync(_tableRef); }
                catch (InvalidOperationException) { }
                catch (JSDisconnectedException) { }
                catch (JSException) { }
            }
        }

        // (Re)attach the IntersectionObserver to the sentinel while in infinite mode. A render that
        // inserts rows before the tail can replace the sentinel element; the observer would then keep
        // watching a detached node and the next page would never load. The element reference id tells
        // us when the captured sentinel changed.
        if (_infiniteMode)
        {
            var sentinelId = _infiniteSentinel.Id;
            if (!string.IsNullOrEmpty(sentinelId)
                && (!_infiniteObserverReady || sentinelId != _infiniteObservedSentinelId))
            {
                if (_infiniteObserverReady) await DisposeInfiniteObserverAsync();
                _infiniteRef ??= DotNetObjectReference.Create(this);
                try
                {
                    await Grid.InitInfiniteAsync(_infiniteSentinel, _wrapperRef, _infiniteRef, "160px");
                    _infiniteObservedSentinel = _infiniteSentinel;
                    _infiniteObservedSentinelId = sentinelId;
                    _infiniteObserverReady = true;
                }
                catch (InvalidOperationException) { }
                catch (JSDisconnectedException) { }
                catch (JSException) { }
            }
        }
        else if (_infiniteObserverReady)
        {
            await DisposeInfiniteObserverAsync();
        }

        await SyncVirtualWindowAsync();
        await EnsurePresentationWatchAsync();
        await SyncCellEditFocusAsync();
    }

    private async Task DisposeInfiniteObserverAsync()
    {
        try { await Grid.DisposeInfiniteAsync(_infiniteObservedSentinel); }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        _infiniteObserverReady = false;
        _infiniteObservedSentinelId = null;
    }

    /// <summary>Stores a width the user dragged on a column and persists the grid layout.</summary>
    /// <param name="key">The stable key of the resized column.</param>
    /// <param name="width">The new width in pixels.</param>
    [JSInvokable]
    public Task OnColumnResized(string key, double width) => InvokeAsync(async () =>
    {
        if (string.IsNullOrEmpty(key) || !double.IsFinite(width) || width <= 0) return;
        var rounded = Math.Round(width, 2);
        if (_columnWidths.TryGetValue(key, out var current) && Math.Abs(current.Pixels - rounded) < 0.5) return;
        // The JS gesture already applied this width to the header, the table width, the frozen offsets
        // and the aria range, so the layout sync after the render would only repeat it. It is still
        // needed when the width changes the layout mode itself - the first width on a table that was
        // not fixed, or the width that makes every column sized - so then leave the sync to run.
        var hadWidth = _hasVisibleColumnWidth;
        var wasExact = _visibleColumnWidthsExact;
        _columnWidths[key] = ColumnWidthOverride.FromPixels(rounded);
        RebuildGridColumns();
        if (hadWidth == _hasVisibleColumnWidth && wasExact == _visibleColumnWidthsExact)
            _lastSyncedLayout = _layoutSignature;
        await SaveStateAsync();
        StateHasChanged();
    });

    /// <summary>Clears a width the user set by resizing and returns the column to its declared width.</summary>
    /// <param name="key">The stable key of the column.</param>
    [JSInvokable]
    public Task ResetColumnWidth(string key) => InvokeAsync(async () =>
    {
        if (string.IsNullOrEmpty(key) || !_columnWidths.Remove(key)) return;
        // The JS side applied nothing here, so the layout sync has to follow this render.
        RebuildGridColumns();
        await SaveStateAsync();
        StateHasChanged();
    });

    /// <summary>Tears down JS interop and observers.</summary>
    public override async ValueTask DisposeAsync()
    {
        _attachedContext?.Detach(this);
        _attachedContext = null;
        _providerCts?.Cancel();
        _providerCts?.Dispose();
        await DisposePresentationWatchAsync();
        await DisposeInfiniteObserverAsync();
        await DisposeVirtualWindowAsync();
        await DisposeCellInteractionsAsync();
        _infiniteRef?.Dispose();
        _resizeRef?.Dispose();
        _shortcutsRef?.Dispose();
        _cellInteractionRef?.Dispose();
        await base.DisposeAsync();
    }

}
