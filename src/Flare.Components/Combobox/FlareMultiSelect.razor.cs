using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.JSInterop;
using Flare.Abstractions;
using Flare.Abstractions.Tokens;
using Flare.Theming;
using Flare.Components.Resources;
using Flare.Components.Services;
using Flare.Components.Security;
using Flare.Icons;
using Flare.Components.Combobox;
using System.Globalization;

namespace Flare.Components;

// Code-behind for FlareMultiSelect: parameters, selection state and engine wiring.
/// <summary>Multi-value dropdown select over the shared field engine: choose several values from
/// the fixed <see cref="Items"/> list or declarative <c>&lt;option&gt;</c> children, with optional
/// in-field search, chips, select-all, clear and max selections. Typed text never creates a value;
/// for free-typed tags with suggestions use <see cref="FlareTagField{TValue}"/>. Both share the
/// field chrome, popup/listbox engine and FlareChipStrip.</summary>
public partial class FlareMultiSelect<TValue>
{
    /// <summary>The bound collection of selected values (supports <c>@bind-Values</c>).</summary>
    [Parameter] public IReadOnlyList<TValue> Values { get; set; } = System.Array.Empty<TValue>();

    /// <summary>Callback invoked when the selection changes, enabling <c>@bind-Values</c>.</summary>
    [Parameter] public EventCallback<IReadOnlyList<TValue>> ValuesChanged { get; set; }

    /// <summary>Expression used to bind and validate the field against an <c>EditContext</c>.</summary>
    [Parameter] public Expression<Func<IReadOnlyList<TValue>>>? For { get; set; }

    /// <summary>Fixed collection of items to choose from. For values created from free text use <see cref="FlareTagField{TValue}"/>.</summary>
    [Parameter] public IEnumerable<TValue>? Items { get; set; }

    /// <summary>
    /// Declarative options as native <c>&lt;option&gt;</c> child markup. Two attributes are read:
    /// <c>value</c> (falling back to the label text when absent) and <c>disabled</c>, which makes the
    /// option visible but not selectable and skipped by the arrow keys - the same thing
    /// <c>ItemDisabled</c> says for the <see cref="Items"/> path. Grouping is not declarative; use
    /// <c>GroupBy</c>.
    /// <para>
    /// Declared options take precedence over <see cref="Items"/>; content that declares none leaves
    /// <see cref="Items"/> in charge, so a wrapper component forwarding <c>@ChildContent</c> - which
    /// compiles to a non-empty fragment even when its own caller supplied no children - does not
    /// suppress the item list.
    /// </para>
    /// </summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Returns the display text for an item.</summary>
    [Parameter] public Func<TValue, string>? ItemLabel { get; set; }

    /// <summary>Custom render template for a dropdown option row.</summary>
    [Parameter] public RenderFragment<TValue>? ItemTemplate { get; set; }

    /// <summary>Custom render template for a selected chip's content.</summary>
    [Parameter] public RenderFragment<TValue>? ChipTemplate { get; set; }

    /// <summary>Returns the group label for an item; when non-null, options are grouped under headers.</summary>
    [Parameter] public Func<TValue, string>? GroupBy { get; set; }

    /// <summary>Returns whether an item is disabled (shown, never committable).</summary>
    [Parameter] public Func<TValue, bool>? ItemDisabled { get; set; }

    /// <summary>Renders the selected values as removable chips instead of a comma list.</summary>
    [Parameter] public bool Chips { get; set; }

    /// <summary>Shows a select-all row at the top of the dropdown.</summary>
    [Parameter] public bool ShowSelectAll { get; set; }

    /// <summary>Maximum number of selected items; 0 means unlimited.</summary>
    [Parameter] public int MaxSelections { get; set; }

    /// <summary>Invoked when a pick is rejected because <see cref="MaxSelections"/> is reached.</summary>
    [Parameter] public EventCallback OnMaxSelectionsReached { get; set; }

    /// <summary>Shows an in-field search input that filters the options as the user types.</summary>
    [Parameter] public bool Searchable { get; set; }

    /// <summary>Ranks filtered options by fuzzy relevance instead of insertion order.</summary>
    [Parameter] public bool Fuzzy { get; set; }

    /// <summary>Custom relevance scorer <c>(item, query) =&gt; score</c>; overrides <see cref="Fuzzy"/>.</summary>
    [Parameter] public Func<TValue, string, double>? RankFunc { get; set; }

    /// <summary>Text shown in the dropdown when a search query matches no options.</summary>
    [Parameter] public string? NoResultsText { get; set; }

    /// <summary>Shows a clear button that resets the selection.</summary>
    [Parameter] public bool Clearable { get; set; }

    /// <summary>Whether the dropdown is open (supports <c>@bind-Open</c>).</summary>
    [Parameter] public bool Open { get; set; }

    /// <summary>Callback invoked when the open state changes.</summary>
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }

    /// <summary>Option count above which the dropdown virtualizes (when not grouped). Default: 50.</summary>
    [Parameter] public int VirtualThreshold { get; set; } = 50;

    /// <summary>
    /// Selects the virtualizer engine when the dropdown virtualizes. The default,
    /// <see cref="VirtualizationMode.Auto"/>, and <see cref="VirtualizationMode.ScrollWindow"/> use
    /// the measured scroll-driven window; <see cref="VirtualizationMode.Virtualize"/> forces the
    /// fixed-item virtualizer as an escape hatch.
    /// </summary>
    [Parameter] public VirtualizationMode VirtualMode { get; set; } = VirtualizationMode.Auto;

    // Variant, Size and Typo are inherited from FlareFieldBase.

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.Multiselect.Root;

    // Chips wrap to rows inside the well, so the well grows from the family height ramp as a floor
    // (FieldGrow) instead of clipping the rows at the fixed single-line height.
    private static readonly string _controlClass =
        Css.Classes.Input.Field + " " + Css.Classes.Multiselect.Control;
    private static readonly string _chipsControlClass =
        _controlClass + " " + Css.Classes.Input.FieldGrow;

    private ComboboxState<TValue> _state = default!;
    private readonly CancelScope _typeaheadCts = new();
    private FlareFieldChrome? _chrome;
    private FlarePopup? _popup;
    private ElementReference _controlEl;
    private ElementReference _inputRef;
    private bool _focusQueued;
    private bool _wasOpen;
    private DeclaredOptionSet<TValue>? _declared;
    private DeclaredOptions.DeclaredOptionsCache<TValue>? _declaredCache;
    private IReadOnlyList<TValue>? _sourceCache;
    private DeclaredOptionSet<TValue>? _sourceDeclared;
    private IEnumerable<TValue>? _sourceItemsCacheFor;

    // The live selection for display (the engine is the source of truth once open).
    private IReadOnlyList<TValue> _selected => _state.Selection.Selected;

    private readonly string _controlId = $"flare-multiselect-{Guid.NewGuid():N}";
    private string _labelId = string.Empty;
    private string _errorId = string.Empty;
    private string _helperId = string.Empty;
    private string _listboxId = string.Empty;
    private bool _hasLabel => LabelContent is not null || !string.IsNullOrEmpty(Label);

    private bool _activeDescendantBuilt;
    private int _activeDescendantIndex = -1;
    private bool _activeDescendantOpen;
    private string? _activeDescendantCache;
    private string? _activeDescendantId
    {
        get
        {
            var open = _state.IsOpen;
            var highlighted = _state.HighlightedIndex;
            if (_activeDescendantBuilt && _activeDescendantOpen == open && _activeDescendantIndex == highlighted)
                return _activeDescendantCache;
            _activeDescendantBuilt = true;
            _activeDescendantOpen = open;
            _activeDescendantIndex = highlighted;
            _activeDescendantCache = open && highlighted >= 0 ? $"{_listboxId}-opt-{highlighted}" : null;
            return _activeDescendantCache;
        }
    }

    private string? _displayedError => DisplayedError(ErrorText);

    private bool _typoStyleBuilt;
    private TypographyScale? _typoStyleTypo;
    private string? _typoStyleCache;
    private string? _typoStyle
    {
        get
        {
            if (_typoStyleBuilt && Nullable.Equals(_typoStyleTypo, Typo)) return _typoStyleCache;
            _typoStyleBuilt = true;
            _typoStyleTypo = Typo;
            _typoStyleCache = Typo is { } typo ? FlareTypography.FontStyle(typo) : null;
            return _typoStyleCache;
        }
    }
    private Func<TValue, string>? _resolveLabelFunc;
    private Func<TValue, string> ResolveLabelFunc => _resolveLabelFunc ??= ResolveLabel;
    private EventCallback<TValue>? _removeOneEventCache;
    private EventCallback<TValue> _removeOneEvent => _removeOneEventCache ??= EventCallback.Factory.Create<TValue>(this, RemoveOneAsync);
    private EventCallback<TValue>? _selectEventCache;
    private EventCallback<TValue> _selectEvent => _selectEventCache ??= EventCallback.Factory.Create<TValue>(this, HandleSelectAsync);
    private EventCallback<int>? _hoverEventCache;
    private EventCallback<int> _hoverEvent => _hoverEventCache ??= EventCallback.Factory.Create<int>(this, HandleHover);
    private EventCallback? _dismissEventCache;
    private EventCallback _dismissEvent => _dismissEventCache ??= EventCallback.Factory.Create(this, HandleDismissAsync);

    private bool _showPlaceholder => _selected.Count == 0 && !Searchable && !string.IsNullOrEmpty(Placeholder);

    // Controlled vs uncontrolled (mirrors the pre-rebuild FlareMultiSelect).
    private IReadOnlyList<TValue>? _prevValues;
    private bool _seeded;
    private bool Controlled => ValuesChanged.HasDelegate;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        _labelId = $"{_controlId}-label";
        _errorId = $"{_controlId}-err";
        _helperId = $"{_controlId}-help";
        _listboxId = $"{_controlId}-listbox";
        _state = new ComboboxState<TValue>(BuildPolicy());
        _state.Changed += OnStateChanged;
        _state.ScrollRequested += OnScrollRequested;
    }

    private Func<TValue, string>? _labelDelegate;
    private Func<TValue, bool>? _disabledDelegate;
    private ComboboxPolicy<TValue>? _policyCache;
    private Func<TValue, string>? _policyLabel;
    private Func<TValue, string>? _policyGroup;
    private Func<TValue, string, double>? _policyRank;
    private bool _policyFuzzy;
    private int _policyMaxSelections;

    private ComboboxPolicy<TValue> BuildPolicy()
    {
        var label = ItemLabel ?? (_labelDelegate ??= ResolveLabel);
        if (_policyCache is not null && ReferenceEquals(_policyLabel, label)
            && ReferenceEquals(_policyGroup, GroupBy) && ReferenceEquals(_policyRank, RankFunc)
            && _policyFuzzy == Fuzzy && _policyMaxSelections == MaxSelections)
            return _policyCache;
        _policyLabel = label;
        _policyGroup = GroupBy;
        _policyRank = RankFunc;
        _policyFuzzy = Fuzzy;
        _policyMaxSelections = MaxSelections;
        return _policyCache = ComboboxPolicy<TValue>.ForMultiSelect() with
        {
            Label = label,
            Group = GroupBy,
            ItemDisabled = _disabledDelegate ??= ResolveDisabled,
            Fuzzy = Fuzzy,
            RankScorer = RankFunc,
            Comparer = EqualityComparer<TValue>.Default,
            MaxSelections = MaxSelections,
            Searchable = true,
        };
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        UpdateFieldIdentifier(For);
        _state.SetPolicy(BuildPolicy());

        // Push the controlled/uncontrolled selection into the engine when it changes externally.
        if (Controlled || !_seeded)
        {
            _state.SetSelection(Values);
            _seeded = true;
        }
        else if (!ReferenceEquals(Values, _prevValues))
        {
            _state.SetSelection(Values);
        }
        _prevValues = Values;

        // The fragment delegate is new on every parent render; the cache compares its rendered frames
        // and returns the previous set without reparsing when the options did not change.
        _declared = DeclaredOptions.ParseOrNullCached<TValue>(ChildContent, ref _declaredCache, EqualityComparer<TValue>.Default);
        _state.SetSource(SourceItems());

        // Two-way Open is only honored when the consumer controls it (binds OpenChanged); otherwise the
        // open state is internal and must not be forced closed by an unbound Open=false on every re-render.
        if (OpenChanged.HasDelegate && Open != _state.IsOpen)
        {
            if (Open) _state.Open(); else _state.Close();
        }
    }

    // Both sources answer. A declared `<option disabled>` and an ItemDisabled predicate say the same
    // thing about the same item, so the declarative and the data-driven paths give identical semantics
    // and a caller using both gets the union rather than whichever the shell happened to read first.
    private bool ResolveDisabled(TValue item)
        => (_declared is not null && _declared.IsDisabled(item)) || (ItemDisabled is not null && ItemDisabled(item));

    private IReadOnlyList<TValue> SourceItems()
    {
        var declared = _declared;
        if (_sourceCache is not null && ReferenceEquals(declared, _sourceDeclared) &&
            ReferenceEquals(Items, _sourceItemsCacheFor))
            return _sourceCache;

        _sourceDeclared = declared;
        _sourceItemsCacheFor = Items;
        _sourceCache = declared is not null
            ? declared.Values
            : Items is null ? System.Array.Empty<TValue>() : Items as IReadOnlyList<TValue> ?? Items.ToList();
        return _sourceCache;
    }

    // The engine mutates its selection list in place, so the cache compares its contents rather than the
    // list reference: an unchanged selection costs comparisons only, a changed one rebuilds the string.
    private TValue[] _selectedTextItems = [];
    private int _selectedTextCount = -1;
    private string? _selectedTextCache;
    private DeclaredOptionSet<TValue>? _selectedTextDeclared;
    private Func<TValue, string>? _selectedTextLabel;
    private FlareLocalizationState? _selectedTextState;
    private CultureInfo? _selectedTextCulture;
    private string SelectedText()
    {
        var selected = _selected;
        if (selected.Count == 0) return string.Empty;
        var label = ItemLabel;
        if (_selectedTextCache is not null && _selectedTextCount == selected.Count
            && ReferenceEquals(_selectedTextDeclared, _declared)
            && ReferenceEquals(_selectedTextLabel, label)
            && ReferenceEquals(_selectedTextState, LocalizationState)
            && Equals(_selectedTextCulture, InterfaceCulture)
            && SelectedItemsEqual(selected)) return _selectedTextCache;
        if (_selectedTextItems.Length < selected.Count)
            _selectedTextItems = new TValue[Math.Max(selected.Count, Math.Max(4, _selectedTextItems.Length * 2))];
        for (var i = 0; i < selected.Count; i++) _selectedTextItems[i] = selected[i];
        _selectedTextCount = selected.Count;
        _selectedTextDeclared = _declared;
        _selectedTextLabel = label;
        _selectedTextState = LocalizationState;
        _selectedTextCulture = InterfaceCulture;
        if (selected.Count == 1) return _selectedTextCache = ResolveLabel(selected[0]);
        var sb = new System.Text.StringBuilder();
        for (var i = 0; i < selected.Count; i++)
        {
            if (i > 0) sb.Append(", ");
            sb.Append(ResolveLabel(selected[i]));
        }
        return _selectedTextCache = sb.ToString();
    }

    private bool SelectedItemsEqual(IReadOnlyList<TValue> selected)
    {
        var comparer = EqualityComparer<TValue>.Default;
        for (var i = 0; i < selected.Count; i++)
            if (!comparer.Equals(_selectedTextItems[i], selected[i])) return false;
        return true;
    }

    private string ResolveLabel(TValue item)
    {
        if (ItemLabel is not null) return ItemLabel(item);
        if (_declared is not null && item is not null && _declared.Labels.TryGetValue(item, out var l)) return l;
        return item?.ToString() ?? string.Empty;
    }

    private void OnStateChanged() => InvokeAsync(StateHasChanged);

    private async void OnScrollRequested(int index)
    {
        if (_popup is null) return;
        try { await _popup.ScrollOptionIntoViewAsync($"{_listboxId}-opt-{index}"); }
        catch (ObjectDisposedException) { }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_focusQueued)
        {
            _focusQueued = false;
            try { await _inputRef.FocusAsync(); } catch (Microsoft.JSInterop.JSException) { } catch (InvalidOperationException) { }
        }
    }


    private void OnControlClick()
    {
        if (Disabled || ReadOnly) return;
        if (Searchable)
        {
            if (!_state.IsOpen) _state.Open(FocusStrategy.First);
            _focusQueued = true;
        }
        else
        {
            _state.ToggleOpen();
        }
        _ = NotifyOpenAsync();
    }

    // The chevron's own action: a plain toggle in both modes, where the container click only opens.
    private async Task ToggleOpenAsync()
    {
        if (Disabled || ReadOnly) return;

        if (_state.IsOpen)
        {
            await HandleDismissAsync();
        }
        else
        {
            if (Searchable) _focusQueued = true;
            _state.Open(FocusStrategy.First);
            await NotifyOpenAsync();
        }
    }

    private void OnInputFocus()
    {
        if (Disabled || ReadOnly) return;
        if (!_state.IsOpen) _state.Open(FocusStrategy.First);
        _ = NotifyOpenAsync();
    }

    private void HandleHover(int index) => _state.HighlightAt(index);

    private async Task HandleClearAsync()
    {
        _state.SetSelection(System.Array.Empty<TValue>());
        _state.SetInput(string.Empty);
        await PushValuesAsync();
    }

    private async Task HandleDismissAsync()
    {
        ResetTypeaheadNow();
        _state.SetInput(string.Empty);
        _state.Close();
        await NotifyOpenAsync();
    }

    private async Task PushValuesAsync()
    {
        // Do NOT touch _prevValues here: it tracks the last incoming Values parameter so an unbound
        // (uncontrolled) Values reference stays reference-equal across parent re-renders and the engine's
        // live selection is not reset. Overwriting it with our snapshot made the next OnParametersSet see a
        // spurious change and wipe the selection.
        var snapshot = _selected.ToArray();
        await ValuesChanged.InvokeAsync(snapshot);
        NotifyFieldChanged();
    }

    private async Task NotifyOpenAsync()
    {
        if (_state.IsOpen != _wasOpen)
        {
            _wasOpen = _state.IsOpen;
            await OpenChanged.InvokeAsync(_state.IsOpen);
        }
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        _typeaheadCts.Dispose();
        if (_state is not null)
        {
            _state.Changed -= OnStateChanged;
            _state.ScrollRequested -= OnScrollRequested;
        }
        await base.DisposeAsync();
    }
}
