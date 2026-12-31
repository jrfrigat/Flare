using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components;

// Column structure management: child registration (columns, bands, top-level nodes), projection of
// the declarative <FlareColumn> descriptors into the internal DataGridColumn model, leaf ordering and
// sort-header handling. Split out of FlareDataGrid.razor.
public partial class FlareDataGrid<TItem>
{
    // Set when the column/band structure changes; the projection is rebuilt lazily (EnsureColumnsBuilt)
    // so a burst of N self-registering columns costs one rebuild instead of N (was O(N^2) on first render).
    private bool _columnsDirty = true;
    // Fingerprint of the parameters the projection was last built from; see ColumnStructureSignature.
    private int _columnsSignature;
    private bool _columnsBuilt;

    private RenderFragment? _columnHost;

    // Cached so the grid's own renders do not allocate another host fragment. The host itself decides
    // whether external parameters changed, which keeps internal column notifications from re-executing
    // the caller's descriptor fragment and feeding fresh delegates back into the grid.
    private RenderFragment ColumnHost => _columnHost ??= builder =>
    {
        builder.OpenComponent<FlareDataGridColumnHost>(0);
        builder.AddComponentParameter(1, nameof(FlareDataGridColumnHost.Columns), Columns);
        builder.AddComponentParameter(2, nameof(FlareDataGridColumnHost.Grouping), Grouping);
        builder.AddComponentParameter(3, nameof(FlareDataGridColumnHost.Version), _parametersVersion);
        builder.CloseComponent();
    };

    /// <summary>Number of column projections built so far. Internal diagnostic for performance tests.</summary>
    internal int ColumnRebuildCount { get; private set; }

    private void MarkColumnsDirty() => _columnsDirty = true;

    // Rebuilds the projected columns if a structural change marked them dirty. Called at the top of the
    // render (and the data pipeline) so every read sees an up-to-date column set. A parameter set marks
    // them dirty because a column's own parameters can change without the grid hearing about it; the
    // signature check keeps that cheap: an unchanged set clears the flag without rebuilding.
    private void EnsureColumnsBuilt()
    {
        if (!_columnsDirty) return;
        var signature = ColumnStructureSignature();
        if (_columnsBuilt && signature == _columnsSignature)
        {
            _columnsDirty = false;
            return;
        }
        RebuildGridColumns();
    }

    // Cheap O(cols) fingerprint of everything RebuildGridColumns projects: each column component's
    // parameters, the header-node structure and the controlled order/visibility. Delegates and
    // fragments compare by reference, which is exactly what the projection stores.
    private int ColumnStructureSignature()
    {
        var hash = new HashCode();
        hash.Add(ColumnDefinitions);
        foreach (var column in _columns)
        {
            hash.Add(column);
            hash.Add(column.Title);
            hash.Add(column.TitleContent);
            hash.Add(column.Id);
            hash.Add(column.ValueSelector);
            hash.Add(column.Type);
            hash.Add(column.Format);
            hash.Add(column.NullText);
            hash.Add(column.Align);
            hash.Add(column.Template);
            hash.Add(column.EditTemplate);
            hash.Add(column.Sortable);
            hash.Add(column.SortKey);
            hash.Add(column.Filterable);
            hash.Add(column.FilterType);
            hash.Add(column.FilterOptions);
            hash.Add(column.Frozen);
            hash.Add(column.FrozenRight);
            hash.Add(column.Width);
            hash.Add(column.Resizable);
            hash.Add(column.Editable);
            hash.Add(column.FilterDebounceMs);
            hash.Add(column.ClassFunc);
            hash.Add(column.StyleFunc);
            hash.Add(column.SortComparison);
            hash.Add(column.FilterFunc);
            hash.Add(column.CompositeMode);
            hash.Add(column.ColSpan);
            hash.Add(column.CompositeRevision);
        }
        foreach (var node in _headerNodes) hash.Add(node);
        foreach (var key in _columnOrder) hash.Add(key);
        hash.Add(_columnOrderFromSaved);
        foreach (var key in _hiddenColumns) hash.Add(key);
        return hash.ToHashCode();
    }

    internal void AddColumn(FlareColumnBase<TItem> col)
    {
        if (_columns.Contains(col)) return;
        _columns.Add(col);
        // Columns self-register from their OnInitialized while the grid's own render is still in flight
        // (the <Columns> fragment renders above the table). Mark dirty (rebuilt once on the next render)
        // and request that render so they appear instead of waiting for an unrelated StateHasChanged.
        MarkColumnsDirty();
        NotifyContext(DataGridChange.Columns);
        StateHasChanged();
    }

    internal void RemoveColumn(FlareColumnBase<TItem> col)
    {
        if (!_columns.Remove(col)) return;
        MarkColumnsDirty();
        NotifyContext(DataGridChange.Columns);
        StateHasChanged();
    }
    /// <summary>Returns all column titles. Used by DataGridColumnPicker when Columns parameter is empty.</summary>
    internal IEnumerable<string> GetColumnTitles() => _columns.Select(c => c.Title).Where(t => !string.IsNullOrEmpty(t));

    // Pickable (non-composite) columns as (Key, Title) pairs for the built-in column picker.
    private List<(string Key, string Title)> _pickerColumns =>
        _gridColumns.Where(c => !c.IsComposite).Select(c => (c.Key, c.Title)).ToList();

    /// <summary>Non-composite columns as (Key, Title) pairs, for a bound
    /// <see cref="DataGridColumnPicker{TItem}"/> to render its show/hide list.</summary>
    public IReadOnlyList<(string Key, string Title)> PickableColumns => _pickerColumns;

    /// <summary>Filterable, non-composite columns as (Key, Title) pairs, for a bound
    /// <see cref="DataGridFilterBuilder{TItem}"/> to offer as filter fields.</summary>
    public IReadOnlyList<(string Key, string Title)> FilterableColumns =>
        _gridColumns.Where(c => c.Filterable && !c.IsComposite).Select(c => (c.Key, c.Title)).ToList();

    /// <summary>Keys of the columns currently hidden (a key is absent here when the column is visible).</summary>
    public IReadOnlyCollection<string> HiddenColumnKeys => _hiddenColumns;

    // A flat table with an explicit Width uses fixed layout, so the width comes from the header and
    // does not follow the widest cell. Banded and composite headers keep their own layout: fixed
    // layout splits a band cell's colspan width equally and would ignore the leaf widths.
    private bool _hasVisibleColumnWidthCache;
    private bool _visibleColumnWidthsExactCache;
    private string? _exactTableWidthStyleCache;

    private bool _hasVisibleColumnWidth => _hasVisibleColumnWidthCache;

    // The user's dragged width for a column wins over the declared Width; null falls back to it.
    private string? ColumnWidth(DataGridColumn<TItem> column) =>
        _columnWidths.TryGetValue(column.Key, out var width) ? width.Css : column.Width;

    // A user-dragged width and the CSS it renders as. The header reads Css on every render, so it is
    // formatted once when the width appears, not per render.
    private readonly record struct ColumnWidthOverride(double Pixels, string Css)
    {
        public static ColumnWidthOverride FromPixels(double pixels) =>
            new(pixels, FormattableString.Invariant($"{pixels:0.##}px"));
    }

    // Every visible column declares a plain length: the table keeps exactly their sum. Filling the
    // wrapper instead would divide the spare width over every column, widening compact ones. A
    // composite host column is excluded from the sum today, so a grid that has one can never be
    // "exact" - making it exact from the flat columns alone set the table to e.g. 90px when a 280px
    // card column sat beside it, leaving the grid narrow and detached from the wrapper's width.
    // A leading row header joins the sum when it declares a plain width; without one its automatic
    // width makes the sum impossible, so the table keeps filling its wrapper instead.
    private bool _visibleColumnWidthsExact => _visibleColumnWidthsExactCache;

    // The sum is written as a calc() width, so the table is definite: max-content would follow the
    // header labels and the filter editors and widen the columns past their declared width.
    private string? _exactTableWidthStyle => _exactTableWidthStyleCache;

    // All three width decisions depend only on the projected column set and the hidden set, so they
    // are made once per RebuildGridColumns. The markup reads them several times per render; the old
    // computed properties re-scanned every column and rebuilt the calc() string each time.
    private void BuildWidthCaches()
    {
        _hasVisibleColumnWidthCache = false;
        _visibleColumnWidthsExactCache = false;
        _exactTableWidthStyleCache = null;
        if (_hasBands || _hasBandedComposite) return;

        var visible = 0;
        var exact = true;
        var widths = new List<string>();
        if (_hasRowHeader)
        {
            var headerWidth = RowHeaderWidth;
            if (!string.IsNullOrWhiteSpace(headerWidth)) _hasVisibleColumnWidthCache = true;
            if (IsPlainLength(headerWidth)) widths.Add(headerWidth!.Trim());
            else exact = false;
        }
        foreach (var column in _gridColumns)
        {
            if (_hiddenColumns.Contains(column.Key)) continue;
            if (!column.IsComposite)
            {
                var width = ColumnWidth(column);
                if (!string.IsNullOrWhiteSpace(width)) _hasVisibleColumnWidthCache = true;
                visible++;
                if (IsPlainLength(width)) widths.Add(width!.Trim());
                else exact = false;
            }
            else
            {
                exact = false;
            }
        }

        _visibleColumnWidthsExactCache = exact && visible > 0;
        if (_visibleColumnWidthsExactCache)
            _exactTableWidthStyleCache = $"width:calc({string.Join(" + ", widths)})";
    }

    // Frozen header cells keep their sticky side offset in the rendered style too: a width change
    // replaces the header's style attribute, and without the side offset the resized header would
    // drop its pinning until the next layout sync (which a resize step deliberately does not run).
    // Only plain pixel widths are summed here; anything else is left to updateFrozenOffsets.
    private readonly Dictionary<string, string> _frozenHeaderSideStyleCache = new(StringComparer.Ordinal);

    private void BuildFrozenHeaderStyles()
    {
        _frozenHeaderSideStyleCache.Clear();
        if (_gridColumns.Any(c => c.IsComposite)) return;
        if (!_visibleColumnsCache.Any(c => c.Frozen || c.FrozenRight)) return;

        var leftKnown = true;
        double leftPx = 0;
        if (_hasRowHeader && RowHeaderFrozen)
        {
            if (TryParsePx(RowHeaderWidth, out var rowHeaderPx)) leftPx = rowHeaderPx;
            else leftKnown = false;
        }
        foreach (var column in _visibleColumnsCache)
        {
            if (!column.Frozen) continue;
            if (leftKnown)
                _frozenHeaderSideStyleCache[column.Key] = FormattableString.Invariant($"left:{leftPx:0.##}px");
            if (leftKnown && TryParsePx(ColumnWidth(column), out var widthPx)) leftPx += widthPx;
            else leftKnown = false;
        }

        var rightKnown = true;
        double rightPx = 0;
        for (var i = _visibleColumnsCache.Count - 1; i >= 0; i--)
        {
            var column = _visibleColumnsCache[i];
            if (!column.FrozenRight) continue;
            if (rightKnown)
                _frozenHeaderSideStyleCache[column.Key] = FormattableString.Invariant($"right:{rightPx:0.##}px");
            if (rightKnown && TryParsePx(ColumnWidth(column), out var widthPx)) rightPx += widthPx;
            else rightKnown = false;
        }
    }

    private static bool TryParsePx(string? value, out double pixels)
    {
        pixels = 0;
        if (string.IsNullOrWhiteSpace(value)) return false;
        var span = value.AsSpan().Trim();
        if (span.EndsWith("px", StringComparison.OrdinalIgnoreCase)) span = span[..^2].TrimEnd();
        else if (span is not "0") return false;
        return double.TryParse(span, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out pixels) && pixels >= 0;
    }

    private string? ColumnHeaderStyle(DataGridColumn<TItem> column)
    {
        var width = ColumnWidth(column);
        var hasSide = _frozenHeaderSideStyleCache.TryGetValue(column.Key, out var side);
        if (string.IsNullOrEmpty(width)) return hasSide ? side : null;
        return hasSide ? $"width:{width};{side}" : $"width:{width}";
    }

    private string? RowHeaderHeadStyle
    {
        get
        {
            var hasWidth = !string.IsNullOrEmpty(RowHeaderWidth);
            if (!hasWidth) return RowHeaderFrozen ? "left:0px" : null;
            return RowHeaderFrozen ? $"width:{RowHeaderWidth};left:0px" : $"width:{RowHeaderWidth}";
        }
    }

    private static readonly string[] LengthUnits =
    [
        "px", "rem", "em", "ex", "ch", "cm", "mm", "q", "in", "pt", "pc",
        "vw", "vh", "vmin", "vmax", "svw", "svh", "lvw", "lvh", "dvw", "dvh"
    ];

    // A width calc() can add up as a length. Anything else - a percentage, a keyword, a function -
    // stays a share of the table, and the grid keeps filling its container.
    private static bool IsPlainLength(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        var text = value.AsSpan().Trim();
        var digits = 0;
        var i = 0;
        while (i < text.Length && char.IsAsciiDigit(text[i])) { i++; digits++; }
        if (i < text.Length && text[i] == '.')
        {
            i++;
            while (i < text.Length && char.IsAsciiDigit(text[i])) { i++; digits++; }
        }
        if (digits == 0) return false;
        if (i == text.Length) return text is "0";
        var unit = text[i..];
        foreach (var candidate in LengthUnits)
        {
            if (unit.Equals(candidate, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }

    /// <summary>Toggles a column's visibility by its stable key. Used by a bound
    /// <see cref="DataGridColumnPicker{TItem}"/>; honors controlled <c>HiddenColumns</c>.</summary>
    public Task ToggleColumnAsync(string key) => ToggleColumnVisibility(key);

    // Toggle a column's visibility by key. Honors controlled HiddenColumns via the change callback.
    private async Task ToggleColumnVisibility(string key)
    {
        if (!_hiddenColumns.Remove(key)) _hiddenColumns.Add(key);
        RebuildGridColumns();
        if (HiddenColumnsChanged.HasDelegate) await HiddenColumnsChanged.InvokeAsync([.. _hiddenColumns]);
        if (OnStateChanged.HasDelegate) await OnStateChanged.InvokeAsync(BuildState());
        await SaveStateAsync();
        NotifyContext(DataGridChange.Columns);
        StateHasChanged();
    }

    /// <summary>Registers a top-level band. Called by <see cref="FlareColumnBand"/> on initialization.</summary>
    public void AddBand(FlareColumnBand band)
    {
        if (_headerNodes.Contains(band)) return;
        _headerNodes.Add(band);
        NotifyStructureChanged();
    }

    /// <summary>Unregisters a top-level band on dispose.</summary>
    public void RemoveBand(FlareColumnBand band)
    {
        if (_headerNodes.Remove(band)) NotifyStructureChanged();
    }

    /// <summary>Registers a top-level (non-banded) column in the header structure.</summary>
    internal void AddTopLevelColumn(FlareColumnBase column)
    {
        if (_headerNodes.Contains(column)) return;
        _headerNodes.Add(column);
        NotifyStructureChanged();
    }

    /// <summary>Removes a top-level column from the header structure on dispose.</summary>
    internal void RemoveTopLevelColumn(FlareColumnBase column)
    {
        if (_headerNodes.Remove(column)) NotifyStructureChanged();
    }

    /// <summary>Re-projects columns and re-renders when the header structure (columns/bands) changes.</summary>
    public void NotifyStructureChanged()
    {
        MarkColumnsDirty();
        NotifyContext(DataGridChange.Columns);
        StateHasChanged();
    }

    // Cached header-node views, refreshed by RebuildGridColumns (structure changes only) so the header
    // render and FlattenLeafOrder don't re-sort/allocate on every property read.
    private List<FlareColumnBase> _orderedHeaderNodesCache = [];
    private List<FlareColumnBand> _topBandsCache = [];
    private bool _hasBandsCache;
    private int _bandRowCountCache;
    // Signature of the visible layout (key:width:frozen) - drives the frozen-offset JS sync so it
    // runs on structural/width changes, not on every render.
    private string _layoutSignature = "";

    // Project column sources into the single internal model and refresh derived caches.
    private void RebuildGridColumns()
    {
        _columnsDirty = false;
        // Refresh header-node caches first: FlattenLeafOrder and the banded header render read them.
        _orderedHeaderNodesCache = _headerNodes.OrderBy(n => n.DeclarationOrder).ToList();
        _topBandsCache = _orderedHeaderNodesCache.OfType<FlareColumnBand>().ToList();
        _hasBandsCache = _topBandsCache.Count > 0;
        _bandRowCountCache = _topBandsCache.Count > 0 ? _topBandsCache.Max(b => b.Depth) + 1 : 0;

        var list = new List<DataGridColumn<TItem>>(_columns.Count);
        foreach (var c in _columns)
        {
            var composite = c.CompositeRows.Count > 0 ? c.CompositeRows : null;
            list.Add(new DataGridColumn<TItem>
            {
                Title = c.Title,
                TitleContent = c.TitleContent,
                Id = c.Id,
                Value = c.TypedValue is null ? c.ValueSelector : null,
                ValueAccessor = c.TypedValue,
                Type = c.Type,
                Format = c.Format,
                NullText = c.NullText,
                ExcludeFromCellSelection = c.ExcludeFromCellSelection,
                Align = c.Align,
                CellTemplate = c.Template,
                EditTemplate = c.EditTemplate,
                // A composite host is a layout column: not sortable/filterable/editable.
                Sortable = composite is null && c.Sortable,
                SortKey = c.SortKey,
                Filterable = composite is null && c.Filterable,
                FilterType = c.FilterType,
                FilterOptions = c.FilterOptions,
                Frozen = c.Frozen,
                FrozenRight = c.FrozenRight,
                Width = c.Width,
                Resizable = c.Resizable,
                Editable = composite is null && c.Editable,
                FilterDebounceMs = c.FilterDebounceMs,
                ClassFunc = c.ClassFunc,
                StyleFunc = c.StyleFunc,
                SortComparison = composite is null ? c.SortComparison : null,
                FilterFunc = composite is null ? c.FilterFunc : null,
                CompositeRows = composite,
                CompositeMode = c.CompositeMode,
            });
        }
        // Columns supplied as data. They come after the markup ones, which own header positions through
        // their band structure; a definition whose key is already taken is dropped rather than producing
        // two columns that would share a sort key, a filter slot and a visibility entry.
        if (ColumnDefinitions is not null)
        {
            var keys = new HashSet<string>(list.Count, StringComparer.Ordinal);
            foreach (var c in list) keys.Add(c.Key);
            foreach (var def in ColumnDefinitions)
                if (keys.Add(def.Key))
                    list.Add(def);
        }
        // Order columns to match the header leaf order (authoritative, and robust against
        // child-registration timing). For a flat grid this is just the declaration order.
        if (_headerNodes.Count > 0)
        {
            var leafOrder = FlattenLeafOrder();
            var leafIndex = new Dictionary<string, int>(leafOrder.Count, StringComparer.Ordinal);
            for (var i = 0; i < leafOrder.Count; i++) leafIndex.TryAdd(leafOrder[i], i);
            list = [.. list.OrderBy(c => leafIndex.TryGetValue(c.Key, out var index) ? index : int.MaxValue)];
        }
        // Apply the user/host column order overlay. A restored saved order anchors the columns absent
        // from it (declared after the order was stored) before the next listed column declared after
        // them, so a new leading column is not pushed behind a trailing filler column. An explicit
        // order from the host keeps the documented rule: unlisted columns go to the end.
        if (_columnOrder.Count > 0)
        {
            list = ApplyColumnOrder(list, _columnOrder, _columnOrderFromSaved);
        }

        _gridColumns = list;
        _headerClasses.Clear();
        foreach (var column in list) _headerClasses[column] = BuildThClass(column);
        _visibleColumnsCache = list.Where(c => !_hiddenColumns.Contains(c.Key)).ToList();
        BuildWidthCaches();
        BuildFrozenHeaderStyles();
        _columnStrategies = null; // depends only on the column set; rebuilt lazily
        InvalidateSelectorCache();
        _layoutSignature = string.Join("|", _visibleColumnsCache
            .Select(c => $"{c.Key}:{ColumnWidth(c)}:{c.Frozen}:{c.FrozenRight}"))
            + (_hasRowHeader ? $"|rh:{RowHeaderWidth}:{RowHeaderFrozen}" : "");
        _columnsSignature = ColumnStructureSignature();
        _columnsBuilt = true;
        ColumnRebuildCount++;
    }

    // Orders the declared columns by an order overlay. Listed columns follow the overlay. With
    // anchorUnlisted, a column whose key is absent (declared after a saved order was stored) sits
    // immediately before the next listed column declared after it, or at the end when none follows;
    // without it, absent columns keep their declared relative order at the end. Every column is
    // returned exactly once, including columns that share a key.
    private static List<DataGridColumn<TItem>> ApplyColumnOrder(
        List<DataGridColumn<TItem>> columns,
        IReadOnlyList<string> order,
        bool anchorUnlisted)
    {
        var orderIndex = new Dictionary<string, int>(order.Count, StringComparer.Ordinal);
        for (var i = 0; i < order.Count; i++) orderIndex.TryAdd(order[i], i);

        var byKey = new Dictionary<string, List<DataGridColumn<TItem>>>(columns.Count, StringComparer.Ordinal);
        foreach (var column in columns)
        {
            if (!byKey.TryGetValue(column.Key, out var sameKey)) byKey[column.Key] = sameKey = [];
            sameKey.Add(column);
        }

        Dictionary<string, List<DataGridColumn<TItem>>>? anchored = null;
        var trailing = new List<DataGridColumn<TItem>>();
        if (anchorUnlisted)
        {
            string? nextListed = null;
            for (var i = columns.Count - 1; i >= 0; i--)
            {
                var column = columns[i];
                if (orderIndex.ContainsKey(column.Key))
                {
                    nextListed = column.Key;
                    continue;
                }
                if (nextListed is null)
                {
                    trailing.Add(column);
                }
                else
                {
                    anchored ??= new(StringComparer.Ordinal);
                    if (!anchored.TryGetValue(nextListed, out var group)) anchored[nextListed] = group = [];
                    group.Add(column);
                }
            }
            // Collected right to left; put the runs back into declared left-to-right order.
            trailing.Reverse();
            if (anchored is not null)
                foreach (var group in anchored.Values) group.Reverse();
        }
        else
        {
            foreach (var column in columns)
                if (!orderIndex.ContainsKey(column.Key)) trailing.Add(column);
        }

        var result = new List<DataGridColumn<TItem>>(columns.Count);
        for (var index = 0; index < order.Count; index++)
        {
            var key = order[index];
            if (orderIndex[key] != index) continue;
            if (anchored is not null && anchored.TryGetValue(key, out var group)) result.AddRange(group);
            if (byKey.TryGetValue(key, out var listed)) result.AddRange(listed);
        }

        result.AddRange(trailing);
        return result;
    }

    private List<DataGridColumn<TItem>> _visibleColumnsCache = [];
    private readonly Dictionary<DataGridColumn<TItem>, string> _headerClasses = new();

    // Cached per-column strategy bundle. Depends only on _gridColumns, so it is computed once per
    // column-set change (cleared in RebuildGridColumns) instead of on every pipeline run.
    private DataGridColumnStrategies<TItem>? _columnStrategies;

    // Returns the per-column strategy overrides handed to the (column-agnostic) pipeline.
    private DataGridColumnStrategies<TItem> BuildColumnStrategies() => _columnStrategies ??= ComputeColumnStrategies();

    // Assembles compiled value selectors for every data column (and composite field) plus any custom
    // SortComparison / FilterFunc. Routing sort/filter through the columns' compiled Field accessors -
    // instead of the pipeline's property-name reflection - makes them work for any accessor (computed,
    // nested, non-POCO row types) and removes per-cell reflection from the hot path.
    private DataGridColumnStrategies<TItem> ComputeColumnStrategies()
    {
        var sortSelectors = CompositeSortSelectors();
        var filterSelectors = CompositeFilterSelectors();
        var columnValues = CompositeColumnValues();
        var comparers = CompositeSortComparers();
        var filters = CompositeColumnFilters();
        Dictionary<string, ColumnDataType>? types = null;
        foreach (var c in _gridColumns)
        {
            if (c.EffectiveValue is { } selector)
            {
                sortSelectors.TryAdd(c.Key, selector);   // composite field keys ("Host/Field") never collide
                filterSelectors.TryAdd(c.Key, selector);
            }
            if (c.ValueAccessor is { } typed) (columnValues ??= new(StringComparer.Ordinal)).TryAdd(c.Key, typed);
            if (c.SortComparison is not null) (comparers ??= new(StringComparer.Ordinal)).TryAdd(c.Key, c.SortComparison);
            if (c.FilterFunc is not null) (filters ??= new(StringComparer.Ordinal)).TryAdd(c.Key, c.FilterFunc);
            // Resolve the type once (Auto samples the data) so the pipeline can compare numbers/dates by value.
            var type = ResolveColumnDataType(c.Key, c.Type);
            if (type is not (ColumnDataType.Text or ColumnDataType.Auto))
                (types ??= new(StringComparer.Ordinal))[c.Key] = type;
        }
        return new DataGridColumnStrategies<TItem>
        {
            SortSelectors = sortSelectors.Count > 0 ? sortSelectors : null,
            FilterSelectors = filterSelectors.Count > 0 ? filterSelectors : null,
            SortComparers = comparers,
            ColumnFilters = filters,
            ColumnTypes = types,
            ColumnValues = columnValues is { Count: > 0 } ? columnValues : null,
        };
    }

    // Flattens the header tree (_headerNodes) into its left-to-right leaf column order.
    private List<string> FlattenLeafOrder()
    {
        var order = new List<string>();
        void Walk(FlareColumnBase node)
        {
            if (node is FlareColumnBand band)
            {
                foreach (var child in band.Children) Walk(child);
            }
            else order.Add(node.ColumnKey);
        }
        foreach (var n in _orderedHeaderNodes) Walk(n);
        return order;
    }

    private async Task OnHeaderClick(DataGridColumn<TItem> col, MouseEventArgs e)
    {
        if (!col.Sortable) return;

        if (e.ShiftKey)
        {
            var existing = _sortStack.FindIndex(s => s.Column.Key == col.Key);
            if (existing >= 0)
            {
                var (c, dir) = _sortStack[existing];
                if (dir == SortDirection.Ascending)
                    _sortStack[existing] = (c, SortDirection.Descending);
                else
                    _sortStack.RemoveAt(existing);
            }
            else
            {
                _sortStack.Add((col, SortDirection.Ascending));
            }
        }
        else
        {
            var existing = _sortStack.FirstOrDefault(s => s.Column.Key == col.Key);
            _sortStack.Clear();
            if (existing.Column is not null)
            {
                if (existing.Direction == SortDirection.Ascending)
                    _sortStack.Add((col, SortDirection.Descending));
            }
            else
            {
                _sortStack.Add((col, SortDirection.Ascending));
            }
        }

        _sortDir = _sortStack.Count > 0 ? _sortStack[0].Direction : SortDirection.None;
        InvalidateData();
        _page = 0;

        await RaiseSortChangedAsync();
        if (_provider is not null)
            await LoadFromProviderAsync();
    }
}
