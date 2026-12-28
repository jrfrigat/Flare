using System.Text.Json.Serialization.Metadata;
using Flare.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Flare.Components;

/// <summary>
/// One column's menu filter for a <see cref="FlareDataGrid{TItem}"/>: the trigger in the column header,
/// the anchored popup and the draft filter state between them. Typing, searching and checking values
/// re-render this widget only, never the grid.
/// </summary>
/// <remarks>
/// The component is mounted with the header, so its drafts are seeded from
/// <see cref="Filter"/> each time the popup opens. <see cref="DistinctValues"/> is called at that
/// moment, which lets the grid cache the column's values without computing them for every column on
/// every render. The popup is resizable and remembers its size in browser storage under
/// <see cref="SizeStorageKey"/>.
/// </remarks>
public partial class DataGridFilterMenu
{
    [Inject] private IBrowserStorage Storage { get; set; } = default!;
    [Inject] private IBrowserViewportService Viewport { get; set; } = default!;
    [Inject] private IPanelResizeJsService PanelResize { get; set; } = default!;

    /// <summary>Column key recorded on the filter this menu applies.</summary>
    [Parameter, EditorRequired] public string ColumnKey { get; set; } = "";

    /// <summary>Column title shown at the top of the popup.</summary>
    [Parameter, EditorRequired] public string Title { get; set; } = "";

    /// <summary>Markup for the popup title, when the column title needs more than text; falls back to
    /// <see cref="Title"/>.</summary>
    [Parameter] public RenderFragment? TitleContent { get; set; }

    /// <summary>Returns the column's distinct values; called each time the popup opens.</summary>
    [Parameter, EditorRequired] public Func<IReadOnlyList<string>>? DistinctValues { get; set; }

    /// <summary>The filter currently applied to the column, used to seed the drafts on open.</summary>
    [Parameter] public DataGridFilter? Filter { get; set; }

    /// <summary>Whether the column currently has a filter, which paints the trigger and picks the
    /// filled funnel icon.</summary>
    [Parameter] public bool Active { get; set; }

    /// <summary>Browser-storage key the popup size is remembered under.</summary>
    [Parameter, EditorRequired] public string SizeStorageKey { get; set; } = "";

    /// <summary>Maximum height of the value checklist as a CSS length. Null uses the grid's
    /// <c>--flare-datagrid-filter-menu-list-max-height</c>; a user-resized panel stays stronger.</summary>
    [Parameter] public string? MaxHeight { get; set; }

    /// <summary>Invoked with the filter to apply; <c>null</c> clears the column's filter.</summary>
    [Parameter] public EventCallback<DataGridFilter?> Applied { get; set; }

    [CascadingParameter] private IFlareSizeContext? SizeContext { get; set; }

    private FlareSize ChromeSize => FlareSizeResolver.Find(SizeContext) ?? FlareSize.Sm;

    private static readonly JsonTypeInfo<DataGridFilterMenuSizeState> SizeJson =
        DataGridJsonContext.Default.DataGridFilterMenuSizeState;

    private readonly HashSet<string> _checked = new(StringComparer.Ordinal);
    private List<string> _values = [];
    private string _search = "";
    private string _value = "";
    private string _value2 = "";
    private FilterOperator _operator = FilterOperator.Contains;
    private bool _open;

    private ElementReference _triggerRef;
    private ElementReference _widgetRef;
    private FlarePopup? _popup;
    private ElementReference _resizerRef;
    private bool _resizeRegistered;

    private DataGridFilterMenuSizeState? _size;
    private double _liveWidth;
    private double _liveHeight;
    private IAsyncDisposable? _sizeWatch;
    private string? _watchedPanel;
    private int _watchToken;
    private bool _interacted;
    private bool _userResized;
    private bool _disposed;

    private string MenuClass => _size is null
        ? Css.Classes.DataGrid.FilterMenu
        : Css.Classes.DataGrid.FilterMenu + " " + Css.Classes.DataGrid.FilterMenuSized;

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.DataGrid.FilterWidget;

    private string? MenuStyle
    {
        get
        {
            // A user-chosen size wins: the --sized class removes the list cap and the inline height
            // already says how tall the panel is.
            if (_size is { Width: > 0, Height: > 0 } size)
                return FormattableString.Invariant($"width:{size.Width}px;height:{size.Height}px");
            if (string.IsNullOrWhiteSpace(MaxHeight)) return null;
            var safe = Flare.Components.Security.CssValidator.StripDangerous(MaxHeight);
            return string.IsNullOrWhiteSpace(safe)
                ? null
                : $"{Css.Tokens.DataGridField.FilterMenuListMaxHeight}:{safe.Trim()}";
        }
    }

    // The operator select is a boxed combobox with no visible label, so the accessible name travels as
    // an input attribute - the select forwards it to the element that carries role="combobox".
    private IReadOnlyDictionary<string, object> OperatorAttributes =>
        new Dictionary<string, object> { ["aria-label"] = CoreText["DataGrid_FilterOperator"].Value };

    private async Task ToggleAsync()
    {
        if (_open)
        {
            Close();
            return;
        }

        _values = (DistinctValues?.Invoke() ?? []).ToList();
        SeedDraft();
        _search = "";
        _size = await LoadSizeAsync();
        _interacted = false;
        _userResized = false;
        _open = true;
    }

    // A set operator takes its values from the checklist; a null check takes none; a range takes two;
    // every other operator takes one.
    private bool ShowValueField =>
        _operator is not (FilterOperator.In or FilterOperator.NotIn or FilterOperator.IsNull or FilterOperator.IsNotNull);

    private bool ShowSecondValueField =>
        _operator is FilterOperator.Between or FilterOperator.NotBetween;

    // An In/NotIn filter restores its operand set into the checklist; anything else starts with every
    // value checked. The operator and values are restored for every operator the enum has.
    private void SeedDraft()
    {
        _checked.Clear();
        _value2 = "";
        if (Filter is { } filter)
        {
            if (filter.Operator is FilterOperator.In or FilterOperator.NotIn && filter.Values is { } selected)
            {
                foreach (var value in _values)
                    if (selected.Contains(value)) _checked.Add(value);
            }
            else
            {
                foreach (var value in _values) _checked.Add(value);
            }
            _value = filter.Value ?? "";
            _value2 = filter.Value2 ?? "";
            _operator = filter.Operator;
        }
        else
        {
            foreach (var value in _values) _checked.Add(value);
            _value = "";
            _operator = FilterOperator.Contains;
        }
    }

    private void Close() => _open = false;

    private bool AllSelected => _values.All(_checked.Contains);

    private void ToggleAll(bool on)
    {
        _checked.Clear();
        if (on)
            foreach (var value in _values) _checked.Add(value);
    }

    private void SetChecked(string value, bool on)
    {
        if (on) _checked.Add(value);
        else _checked.Remove(value);
    }

    // The distinct values, narrowed by the search text. The list is the grid's cached one, so this
    // scans the column's values only, never the rows.
    private IReadOnlyList<string> VisibleValues()
    {
        if (string.IsNullOrEmpty(_search)) return _values;
        var matches = new List<string>();
        foreach (var value in _values)
            if (value.Contains(_search, StringComparison.OrdinalIgnoreCase)) matches.Add(value);
        return matches;
    }

    // Set operators use the checked values; a null check needs no value; a range needs both ends; any
    // other operator prefers its typed condition. With no condition, an unchecked checklist is still
    // the Excel-style In fallback.
    private async Task ApplyAsync()
    {
        DataGridFilter? filter;
        if (_operator is FilterOperator.In or FilterOperator.NotIn)
        {
            var selected = _values.Where(_checked.Contains).ToList();
            filter = new DataGridFilter(ColumnKey, _operator, Values: selected);
        }
        else if (_operator is FilterOperator.IsNull or FilterOperator.IsNotNull)
        {
            filter = new DataGridFilter(ColumnKey, _operator);
        }
        else if (!string.IsNullOrEmpty(_value)
            && (_operator is not (FilterOperator.Between or FilterOperator.NotBetween) || !string.IsNullOrEmpty(_value2)))
        {
            var value2 = _operator is FilterOperator.Between or FilterOperator.NotBetween ? _value2 : null;
            filter = new DataGridFilter(ColumnKey, _operator, _value, value2);
        }
        else if (_values.Any(value => !_checked.Contains(value)))
        {
            var selected = _values.Where(_checked.Contains).ToList();
            filter = new DataGridFilter(ColumnKey, FilterOperator.In, Values: selected);
        }
        else
        {
            filter = null;
        }
        _open = false;
        await Applied.InvokeAsync(filter);
    }

    private Task ClearAsync()
    {
        _open = false;
        return Applied.InvokeAsync(null);
    }

    // --- Popup size ---------------------------------------------------------------------------

    private async Task<DataGridFilterMenuSizeState?> LoadSizeAsync()
    {
        var stored = await Storage.GetAsync(SizeStorageKey, SizeJson);
        return stored is { Width: > 0, Height: > 0 } ? stored : null;
    }

    // The panel is natively resizable (CSS resize). A pointer-down inside it arms the observer: a size
    // change after that is the user dragging the corner, while a size change before it is the placement
    // engine capping the panel to the room on its side - not a user's choice, and not worth storing.
    private void ArmResize(PointerEventArgs e) => _interacted = true;

    // Pointer-up is the moment the gesture ends and the only moment a new size is worth storing. A
    // click that did not resize leaves the flag clear and stores nothing.
    private async Task OnPointerUp(PointerEventArgs e)
    {
        if (!_userResized || _liveWidth < 1 || _liveHeight < 1) return;
        _userResized = false;
        var size = new DataGridFilterMenuSizeState
        {
            Width = Math.Round(_liveWidth),
            Height = Math.Round(_liveHeight),
        };
        if (_size is { } current
            && Math.Abs(current.Width - size.Width) < 1
            && Math.Abs(current.Height - size.Height) < 1)
            return;
        _size = size;
        await Storage.SetAsync(SizeStorageKey, size, SizeJson);
    }

    // Watches the open panel for the size a user drags it to.
    private async Task SyncSizeWatchAsync()
    {
        if (!_open)
        {
            await DisposeSizeWatchAsync();
            return;
        }
        var panel = _popup?.Panel ?? default;
        if (string.IsNullOrEmpty(panel.Id) || _watchedPanel == panel.Id) return;

        await DisposeSizeWatchAsync();
        _watchedPanel = panel.Id;
        var token = _watchToken;
        try
        {
            var watch = await Viewport.ObserveElementAsync(panel,
                rect =>
                {
                    _liveWidth = rect.Width;
                    _liveHeight = rect.Height;
                    if (_interacted) _userResized = true;
                },
                new ElementObserveOptions { DebounceMs = 0, FireImmediately = false });
            if (_disposed || token != _watchToken || !_open)
            {
                await watch.DisposeAsync();
                return;
            }
            _sizeWatch = watch;
        }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    private async Task DisposeSizeWatchAsync()
    {
        _watchToken++;
        _watchedPanel = null;
        _liveWidth = 0;
        _liveHeight = 0;
        _interacted = false;
        _userResized = false;
        var watch = _sizeWatch;
        _sizeWatch = null;
        if (watch is null) return;
        try { await watch.DisposeAsync(); }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    /// <inheritdoc />
    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        // Fire-and-forget: observation is browser work and must not hold the render pipeline open.
        // The observer starts with the first render after opening; a pointer-down arms it, so the
        // placement engine's cap is never mistaken for a user resize.
        _ = SyncSizeWatchAsync();
        _ = SyncResizeAsync();
        return Task.CompletedTask;
    }

    // Reconciles the shared resize gesture with the popup's open state. The grip is rendered only
    // while the popup is open and the panel element exists; the placement engine observes the size
    // it sets and keeps the panel on screen.
    private async Task SyncResizeAsync()
    {
        if (!_open)
        {
            if (!_resizeRegistered) return;
            _resizeRegistered = false;
            try { await PanelResize.RemoveAsync(_resizerRef); }
            catch (InvalidOperationException) { }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
            return;
        }

        var panel = _popup?.Panel ?? default;
        if (_resizeRegistered || string.IsNullOrEmpty(panel.Id)) return;
        try
        {
            await PanelResize.RegisterAsync(_resizerRef, panel);
            _resizeRegistered = true;
        }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        _disposed = true;
        if (_resizeRegistered)
        {
            _resizeRegistered = false;
            try { await PanelResize.RemoveAsync(_resizerRef); }
            catch (InvalidOperationException) { }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }
        await DisposeSizeWatchAsync();
        await base.DisposeAsync();
    }
}
