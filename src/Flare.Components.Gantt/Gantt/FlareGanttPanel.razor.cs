using System.Runtime.InteropServices;
using Flare.Components.Gantt;
using Microsoft.AspNetCore.Components;

namespace Flare.Components;

/// <summary>
/// One projection on the shared axis of a <see cref="FlareGantt"/>: rows (a list or a tree) and the items, cells,
/// regions, markers and links drawn on them. The panel knows nothing about what a row or an item is - the
/// consumer supplies its own objects and selectors, and decides what the projection means.
/// </summary>
/// <typeparam name="TRow">The consumer's row type.</typeparam>
/// <typeparam name="TItem">The consumer's item type.</typeparam>
public partial class FlareGanttPanel<TRow, TItem> : IGanttPanel
{
    /// <summary>The axis container; a panel must sit inside <see cref="FlareGantt"/>.</summary>
    [CascadingParameter] public FlareGantt? Gantt { get; set; }

    /// <summary>Top-level rows.</summary>
    [Parameter, EditorRequired] public IEnumerable<TRow>? Rows { get; set; }

    /// <summary>Unique key of a row.</summary>
    [Parameter, EditorRequired] public Func<TRow, string> RowKey { get; set; } = default!;

    /// <summary>Child rows; null or empty for a leaf. Turns the panel into a tree.</summary>
    [Parameter] public Func<TRow, IEnumerable<TRow>?>? RowChildren { get; set; }

    /// <summary>Content of the row-header cell; the row key when null.</summary>
    [Parameter] public RenderFragment<TRow>? RowHeader { get; set; }

    /// <summary>Extra CSS class for a row.</summary>
    [Parameter] public Func<TRow, string?>? RowClass { get; set; }

    /// <summary>Whether tree rows start expanded.</summary>
    [Parameter] public bool ExpandedByDefault { get; set; } = true;

    /// <summary>Items drawn as bars.</summary>
    [Parameter] public IEnumerable<TItem>? Items { get; set; }

    /// <summary>Unique key of an item; shared across panels so that selection links projections.</summary>
    [Parameter] public Func<TItem, string>? ItemKey { get; set; }

    /// <summary>Key of the row an item is drawn on.</summary>
    [Parameter] public Func<TItem, string>? ItemRow { get; set; }

    /// <summary>Span of an item; items without a span are not drawn.</summary>
    [Parameter] public Func<TItem, GanttSpan?>? ItemSpan { get; set; }

    /// <summary>Kind key of an item, rendered as a CSS modifier and <c>data-kind</c>.</summary>
    [Parameter] public Func<TItem, string?>? ItemKind { get; set; }

    /// <summary>Extra CSS class for a bar, appended next to the kind and structural classes. It is called
    /// for item-backed bars, including suggested ghosts that carry a source item; a summary bar has no item
    /// and is not called. Null or empty leaves the class list unchanged.</summary>
    [Parameter] public Func<TItem, string?>? ItemClass { get; set; }

    /// <summary>Parts of an item's bar, such as work and waiting. The returned collection is kept as is
    /// until the next layout build, so return a stable collection for the item rather than a shared
    /// buffer that is refilled per call.</summary>
    [Parameter] public Func<TItem, IEnumerable<GanttSegment>?>? ItemSegments { get; set; }

    /// <summary>Completion of an item from 0 to 1, drawn as a fill; null for none.</summary>
    [Parameter] public Func<TItem, double?>? ItemProgress { get; set; }

    /// <summary>Accessible name and default text of an item; the key when null.</summary>
    [Parameter] public Func<TItem, string?>? ItemLabel { get; set; }

    /// <summary>Content inside a bar; the label when null.</summary>
    [Parameter] public RenderFragment<TItem>? ItemTemplate { get; set; }
    /// <summary>Replaces item interaction content inside the geometry and gesture boundary. Own activation or use its standard commands; the item bar becomes a group. Mark secondary actions with data-gantt-no-drag to exclude them from pointer gestures.</summary>
    [Parameter] public RenderFragment<GanttItemContext<TItem>>? ItemInteractionTemplate { get; set; }

    /// <summary>Rich tooltip of a bar, shown in a popover on hover and focus.</summary>
    [Parameter] public RenderFragment<TItem>? ItemTooltip { get; set; }

    /// <summary>
    /// Plain hover text of an item, such as its dates and why it is at risk: the bar's <c>title</c>, so it costs nothing on a
    /// chart of hundreds of bars. The label when null; ignored when <see cref="ItemTooltip"/> is set.
    /// </summary>
    [Parameter] public Func<TItem, string?>? ItemTitle { get; set; }

    /// <summary>Raised when a bar is clicked.</summary>
    [Parameter] public EventCallback<TItem> OnItemClick { get; set; }

    /// <summary>Draws a summary bar over the descendants' items on tree rows that have no items of their own.</summary>
    [Parameter] public bool RollupParents { get; set; }

    /// <summary>Kind key of summary bars.</summary>
    [Parameter] public string SummaryKind { get; set; } = "summary";

    /// <summary>Dependencies between items.</summary>
    [Parameter] public IEnumerable<GanttLink>? Links { get; set; }

    /// <summary>Link types to draw; all when null.</summary>
    [Parameter] public IReadOnlyCollection<GanttLinkType>? LinkTypes { get; set; }

    /// <summary>Highlights the items and links with no slack in the current schedule.</summary>
    [Parameter] public bool ShowCriticalPath { get; set; }

    /// <summary>Per-row values along the axis, such as hours per day with a status; drawn in a strip above the lanes.</summary>
    [Parameter] public IEnumerable<GanttCell>? Cells { get; set; }

    /// <summary>Content of a cell; its text when null.</summary>
    [Parameter] public RenderFragment<GanttCell>? CellTemplate { get; set; }

    /// <summary>Extra CSS class for a cell, appended next to the kind and structural classes.</summary>
    [Parameter] public Func<GanttCell, string?>? CellClass { get; set; }

    /// <summary>Regions of this panel; those without a row key span the whole panel.</summary>
    [Parameter] public IEnumerable<GanttRegion>? Regions { get; set; }

    /// <summary>Extra CSS class for a region, appended next to the kind and structural classes. It also
    /// applies to chart-level regions that span every row, because the panel renders them.</summary>
    [Parameter] public Func<GanttRegion, string?>? RegionClass { get; set; }

    /// <summary>Markers of this panel; those without a row key span the whole panel.</summary>
    [Parameter] public IEnumerable<GanttMarker>? Markers { get; set; }

    /// <summary>Extra CSS class for a marker, appended next to the kind and structural classes. It also
    /// applies to chart-level markers that span every row, because the panel renders them.</summary>
    [Parameter] public Func<GanttMarker, string?>? MarkerClass { get; set; }

    /// <summary>Proposed changes drawn as ghosts, without being applied.</summary>
    [Parameter] public IEnumerable<GanttChange>? Suggested { get; set; }

    /// <summary>Title row of the panel.</summary>
    [Parameter] public RenderFragment? Header { get; set; }

    /// <summary>Stable key of the panel in the chart's <see cref="FlareGantt.PanelSizes"/> and
    /// <see cref="FlareGantt.PanelSizesChanged"/> when the panels are resizable. Keys must be unique among the
    /// chart's panels; null uses a key that lives while the panel is mounted.</summary>
    [Parameter] public string? PanelKey { get; set; }

    /// <summary>Narrowest the panel may get in pixels (for example "96px") in the chart's resizable pane layout;
    /// null keeps two rows of the chart's row height as the minimum. Ignored in the default stacked layout.</summary>
    [Parameter] public string? MinHeight { get; set; }

    /// <summary>Tallest the panel may get in pixels (for example "320px") in the chart's resizable pane layout;
    /// null leaves it unbounded and a value below <see cref="MinHeight"/> behaves as the minimum. Ignored in the
    /// default stacked layout.</summary>
    [Parameter] public string? MaxHeight { get; set; }

    /// <summary>Accessible name of the panel's grid.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.Gantt.Panel;

    private readonly Dictionary<string, bool> _expanded = [];
    private bool? _expandAll;
    private readonly string _id = "g" + Guid.NewGuid().ToString("N")[..8];

    private List<GanttRowLayout<TRow, TItem>> _rows = [];
    private bool _viewportOnly;
    private bool _hasLayout;
    private bool _layoutDirty;

    public FlareGanttPanel() => _laneComparison = CompareLaneOrder;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (Gantt is null) throw new InvalidOperationException($"{nameof(FlareGanttPanel<TRow, TItem>)} must be placed inside {nameof(FlareGantt)}.");
        Gantt.Register(this);
    }

    /// <summary>Expands every tree row.</summary>
    public void ExpandAll() { _expanded.Clear(); _expandAll = true; RenderLayout(); }

    /// <summary>Collapses every tree row.</summary>
    public void CollapseAll() { _expanded.Clear(); _expandAll = false; RenderLayout(); }

    /// <summary>Rebuilds the row layout from the current parameters and callbacks and re-renders the
    /// panel. Call it after mutating item or row objects in place, or when a projection callback now
    /// returns another result for the same data; a new collection instance or a changed parameter
    /// rebuilds the layout on its own.</summary>
    public void Refresh() => InvokeAsync(RenderLayout);

    void IGanttPanel.RefreshView() => InvokeAsync(() =>
    {
        _viewportOnly = _hasLayout;
        StateHasChanged();
    });

    void IGanttPanel.RefreshViewport() => InvokeAsync(() =>
    {
        _viewportOnly = _hasLayout;
        StateHasChanged();
    });

    private void RenderLayout()
    {
        _layoutDirty = true;
        _viewportOnly = false;
        StateHasChanged();
    }

    string IGanttPanel.Id => _id;

    string IGanttPanel.SizeKey => SizeKey;

    double IGanttPanel.MinHeightPx => PanelMinHeightPx;

    double? IGanttPanel.MaxHeightPx => PanelMaxHeightPx;

    private string SizeKey => string.IsNullOrEmpty(PanelKey) ? _id : PanelKey;

    private double PanelMinHeightPx => GanttFormat.ParsePx(MinHeight) ?? Math.Max(1, (Gantt?.RowHeight ?? 36) * 2);

    private double? PanelMaxHeightPx => GanttFormat.ParsePx(MaxHeight) is { } maximum ? Math.Max(maximum, PanelMinHeightPx) : null;

    // The inline style of the pane: flex share and pixel bounds, then the consumer's own style. The revision
    // custom property changes on a resize even when a controlled chart rejects the new share, so Blazor writes
    // the attribute back and clears the pixel sizes the browser left on the neighbours during the drag.
    private string? PanelStyleAttribute
    {
        get
        {
            var user = Style;
            if (Gantt is not { ResizablePanels: true } gantt) return user;
            var fraction = gantt.PanelFractionOf(this);
            var minimum = PanelMinHeightPx;
            var maximum = PanelMaxHeightPx;
            var revision = gantt.PanelStyleRevision;
            if (_paneStyleRevision == revision && _paneStyleFraction == fraction && _paneStyleMin == minimum
                && _paneStyleMax == maximum && string.Equals(_paneStyleUser, user, StringComparison.Ordinal))
                return _paneStyle;
            _paneStyleRevision = revision;
            _paneStyleFraction = fraction;
            _paneStyleMin = minimum;
            _paneStyleMax = maximum;
            _paneStyleUser = user;
            var maxCss = maximum is { } limit ? $";max-height:{GanttFormat.Px(limit)}" : string.Empty;
            var pane = $"flex:{GanttFormat.Fraction(fraction)} 1 0;min-height:{GanttFormat.Px(minimum)}{maxCss};--_gantt-panel-rev:{revision}";
            _paneStyle = string.IsNullOrEmpty(user) ? pane : $"{pane};{user}";
            return _paneStyle;
        }
    }

    private double _paneStyleFraction = double.NaN;
    private double _paneStyleMin = double.NaN;
    private double? _paneStyleMax;
    private int _paneStyleRevision = -1;
    private string? _paneStyleUser;
    private string _paneStyle = string.Empty;

    private Task OnPanelSplitterChanged(string size) =>
        Gantt is { ResizablePanels: true } gantt && gantt.PreviousPanel(this) is { } previous
            ? gantt.ResizePanelBoundaryAsync(previous, this, size)
            : Task.CompletedTask;

    bool IGanttPanel.Uncovered(double from, double to) => Gantt!.Virtual && (from < _keepFrom || to > _keepTo);

    private bool IsExpanded(string key) => _expanded.TryGetValue(key, out var value) ? value : _expandAll ?? ExpandedByDefault;

    private void Toggle(string key)
    {
        _layoutDirty = true;
        _expanded[key] = !IsExpanded(key);
    }

    // A chart-level AxisHeader caption is drawn once by FlareGantt; a panel-level one has no other renderer,
    // so it keeps its label inside.
    private static bool ShowsInsideLabel(GanttLabelPlacement placement, bool chartLevel) =>
        placement != GanttLabelPlacement.AxisHeader || !chartLevel;

    private void Layout()
    {
        if (_layoutDirty || !_hasLayout || !LayoutInputsMatch()) BuildLayout();
        _layoutDirty = false;
        _viewportOnly = false;
        _hasLayout = true;
        ProjectViewport();
    }

    private string BarClass(GanttBarLayout<TItem> bar)
    {
        var classes = new List<string> { Css.Classes.Gantt.Bar, Css.Classes.Gantt.Kind(bar.Kind) };
        if (bar.IsSummary) classes.Add(Css.Classes.Gantt.BarSummary);
        if (bar.IsSuggested) classes.Add(Css.Classes.Gantt.BarSuggested);
        if (_linkFrom == bar.Key) classes.Add(Css.Classes.Gantt.BarLinkSource);
        if (!bar.IsSuggested && Gantt!.Selected == bar.Key) classes.Add(Css.Classes.Gantt.BarSelected);
        if (ShowCriticalPath && _critical.Contains(bar.Key)) classes.Add(Css.Classes.Gantt.BarCritical);
        if (!bar.IsSummary && bar.Item is { } item && ItemClass?.Invoke(item) is { Length: > 0 } itemClass)
            classes.Add(itemClass);
        return string.Join(' ', classes.Where(c => c.Length > 0));
    }

    private string LinkClass(GanttLinkLayout link) => string.Join(' ', new[]
    {
        Css.Classes.Gantt.Link, Css.Classes.Gantt.LinkType(link.Link.Type), Css.Classes.Gantt.Kind(link.Link.Kind),
        link.Critical ? Css.Classes.Gantt.LinkCritical : ""
    }.Where(c => c.Length > 0));

    private string SpanStyle(GanttSpan span)
    {
        var x = Gantt!.X(span.Start);
        return $"left:{GanttFormat.Px(x)};width:{GanttFormat.Px(Math.Max(1, Gantt.X(span.End) - x))}";
    }

    // A bar far off the drawn columns is skipped - unless it is the one selected or being dragged.
    private bool Drawn(GanttBarLayout<TItem> bar) =>
        Gantt!.InView(bar.Local.X, bar.Local.X + bar.Local.Width) || bar.Key == Gantt.Selected;

    private string BarStyle(GanttBarLayout<TItem> bar) =>
        bar.CachedStyle ??= $"left:{GanttFormat.Px(bar.Local.X)};top:{GanttFormat.Px(bar.Local.Y)};width:{GanttFormat.Px(bar.Local.Width)};height:{GanttFormat.Px(bar.Local.Height)}";

    private string RowStyle(GanttRowLayout<TRow, TItem> row) =>
        row.CachedRowStyle ??= $"height:{GanttFormat.Px(row.Height)}";

    private string TrackStyle(GanttRowLayout<TRow, TItem> row) =>
        row.CachedTrackStyle ??= $"width:{GanttFormat.Px(Gantt!.Width)};height:{GanttFormat.Px(row.Height)}";

    private string SideStyle(GanttRowLayout<TRow, TItem> row) =>
        row.CachedSideStyle ??= $"--_depth:{row.Depth}";

    private string SegmentStyle(GanttBarLayout<TItem> bar, GanttSegment segment)
    {
        var x = Gantt!.X(segment.Span.Start) - bar.Local.X;
        return $"left:{GanttFormat.Px(x)};width:{GanttFormat.Px(Math.Max(1, Gantt.X(segment.Span.End) - Gantt.X(segment.Span.Start)))}";
    }

    private string CellStyle(GanttCell cell) => $"{SpanStyle(cell.Span)};height:{GanttFormat.Px(Gantt!.RowHeight)}";

    private async Task Click(GanttBarLayout<TItem> bar)
    {
        if (bar.IsSuggested) return;
        await Gantt!.Select(bar.Key);
        if (bar.Item is { } item && !bar.IsSummary) await OnItemClick.InvokeAsync(item);
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        Gantt?.Unregister(this);
        await DisposeRowKeyboardAsync();
        await base.DisposeAsync();
    }
}
