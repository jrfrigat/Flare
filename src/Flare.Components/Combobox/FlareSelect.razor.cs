using Flare.Theming;
using Flare.Icons;
using Flare.Components.Services;
using Flare.Components.Security;
using Flare.Components.Resources;
using Flare.Components.Combobox;
using Flare.Abstractions.Tokens;
using Flare.Abstractions;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Forms;
using System.Linq.Expressions;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components;

/// <summary>
/// Single-value dropdown over a list of items: a select-only combobox by default, or a filtering one with
/// <c>Searchable</c>. Rows render as plain labels, as an <c>ItemTemplate</c>, or - with <c>NullOption</c> -
/// as a pinned "no value" row, so a filter select expresses "all" without a sentinel value.
/// </summary>
/// <typeparam name="TValue">Type of the bound value and of the items.</typeparam>
public partial class FlareSelect<TValue>
{
    /// <summary>
    /// Text of a selectable "no value" row prepended to the list - the "All ingredients" / "Any" case.
    /// Choosing it sets <see cref="Value"/> to null, and the closed field then shows this text rather than
    /// the placeholder, so a filter select needs no sentinel value of its own.
    /// <para>
    /// The row is pinned: it stays at the top and survives typing, because a row meaning "no filter" is
    /// useless if searching hides it. <see cref="Clearable"/> composes with it - clearing selects it.
    /// </para>
    /// <para>
    /// Requires a nullable <typeparamref name="TValue"/>. For a struct such as an int or an enum the
    /// default is a real value and cannot mean "none", so binding the nullable form is the only way to
    /// express it; setting this on a non-nullable value type throws rather than selecting zero.
    /// </para>
    /// </summary>
    [Parameter] public string? NullOption { get; set; }

    /// <summary>Rich content for the <see cref="NullOption"/> row, used both in the list and in the closed
    /// field. Falls back to the <see cref="NullOption"/> text.</summary>
    [Parameter] public RenderFragment? NullOptionTemplate { get; set; }

    private bool HasNullOption => NullOption is not null;

    // The null option and the placeholder answer different questions - "no value is chosen, and that is a
    // choice" versus "nothing has been chosen yet" - so only one of them ever shows.
    private bool ShowNullOption => Current is null && !_editing && HasNullOption;

    private static bool IsNullOption(TValue item) => item is null;

    // Fails loudly rather than silently selecting zero: on a non-nullable struct default(TValue) is a real
    // value, so a "no value" row cannot exist and the caller has to bind the nullable form.
    private void GuardNullOption()
    {
        if (!HasNullOption || default(TValue) is null) return;
        throw new InvalidOperationException(
            "FlareSelect: NullOption requires a nullable TValue. TValue is " + typeof(TValue).Name
            + ", whose default is a real value and cannot mean 'no value'. Bind the nullable form instead.");
    }

    // The null row is a real source item, so selection, keyboard navigation and the highlight index all
    // work on it without a second code path in the engine.
    private IReadOnlyList<TValue> WithNullOption(IReadOnlyList<TValue> items)
    {
        if (!HasNullOption) return items;
        var withNull = new List<TValue>(items.Count + 1);
        withNull.Add(default!);
        foreach (var item in items)
            if (item is not null) withNull.Add(item);
        return withNull;
    }

    // The list renders items through ItemTemplate; the null row needs its own content, so the template
    // handed to the option list dispatches on the row instead of the option list learning about it.
    private RenderFragment<TValue>? RowTemplate => ItemTemplate is null && NullOptionTemplate is null
        ? null
        : RenderRow;

    private RenderFragment RenderRow(TValue item) => builder => BuildRow(builder, item);

    private void BuildRow(RenderTreeBuilder builder, TValue item)
    {
        if (item is null)
        {
            if (NullOptionTemplate is not null) builder.AddContent(0, NullOptionTemplate);
            else builder.AddContent(1, NullOption);
        }
        else if (ItemTemplate is not null)
        {
            builder.AddContent(2, ItemTemplate(item));
        }
        else
        {
            builder.AddContent(3, ResolveLabel(item));
        }
    }
    /// <summary>Currently selected value (supports <c>@bind-Value</c>).</summary>
    [Parameter] public TValue? Value { get; set; }

    /// <summary>Callback invoked when the selection changes, enabling <c>@bind-Value</c>.</summary>
    [Parameter] public EventCallback<TValue?> ValueChanged { get; set; }

    /// <summary>Expression used to bind and validate the field against an <c>EditContext</c>.</summary>
    [Parameter] public Expression<Func<TValue>>? For { get; set; }

    /// <summary>Collection of items to populate the dropdown.</summary>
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

    /// <summary>Returns the display text for an item. When null, the declarative label or <c>ToString()</c> is used.</summary>
    [Parameter] public Func<TValue, string>? ItemLabel { get; set; }

    /// <summary>Custom render template for an item (dropdown row and, unless <see cref="SelectedTemplate"/> is set, the trigger).</summary>
    [Parameter] public RenderFragment<TValue>? ItemTemplate { get; set; }

    /// <summary>Custom render template for the selected value in the trigger. Falls back to <see cref="ItemTemplate"/>.</summary>
    [Parameter] public RenderFragment<TValue>? SelectedTemplate { get; set; }

    /// <summary>Returns the group label for an item; when non-null, options are grouped under headers.</summary>
    [Parameter] public Func<TValue, string>? GroupBy { get; set; }

    /// <summary>Returns whether an item is disabled (shown, never committable).</summary>
    [Parameter] public Func<TValue, bool>? ItemDisabled { get; set; }

    /// <summary>Shows an in-field search input that filters the options as the user types.</summary>
    [Parameter] public bool Searchable { get; set; }

    /// <summary>Ranks filtered options by fuzzy relevance (via <see cref="FlareSearch"/>) instead of insertion order.</summary>
    [Parameter] public bool Fuzzy { get; set; }

    /// <summary>Custom relevance scorer <c>(item, query) =&gt; score</c>; overrides <see cref="Fuzzy"/>.</summary>
    [Parameter] public Func<TValue, string, double>? RankFunc { get; set; }

    /// <summary>Text shown in the dropdown when a search query matches no options.</summary>
    [Parameter] public string? NoResultsText { get; set; }

    /// <summary>Shows a clear button that resets the value.</summary>
    [Parameter] public bool Clearable { get; set; }

    /// <summary>Whether the dropdown is open (supports <c>@bind-Open</c>).</summary>
    [Parameter] public bool Open { get; set; }

    /// <summary>Callback invoked when the open state changes, enabling <c>@bind-Open</c>.</summary>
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
    protected override string ComponentCssClass => Css.Classes.Select.Root;

    private ComboboxState<TValue> _state = default!;
    private readonly CancelScope _typeaheadCts = new();
    private FlareFieldChrome? _chrome;
    private FlarePopup? _popup;
    private ElementReference _controlEl;
    private ElementReference _inputRef;
    private bool _editing;
    private bool _focusQueued;
    private bool _wasOpen;
    private DeclaredOptionSet<TValue>? _declared;
    private DeclaredOptions.DeclaredOptionsCache<TValue>? _declaredCache;
    private IReadOnlyList<TValue>? _sourceCache;
    private DeclaredOptionSet<TValue>? _sourceDeclared;
    private IEnumerable<TValue>? _sourceItemsCacheFor;
    private bool _sourceNullOption;

    private readonly string _controlId = $"flare-select-{Guid.NewGuid():N}";
    private string _labelId => $"{_controlId}-label";
    private bool _hasLabel => LabelContent is not null || !string.IsNullOrEmpty(Label);
    private string _errorId => $"{_controlId}-err";
    private string _helperId => $"{_controlId}-help";
    private string _listboxId => $"{_controlId}-listbox";
    private string? _describedBy =>
        !string.IsNullOrEmpty(_displayedError) ? _errorId :
        !string.IsNullOrEmpty(HelperText) ? _helperId : null;
    private string? _activeDescendantId =>
        _state.IsOpen && _state.HighlightedIndex >= 0 ? $"{_listboxId}-opt-{_state.HighlightedIndex}" : null;

    private string? _displayedError => DisplayedError(ErrorText);

    private bool _showPlaceholder => Current is null && !_editing && !HasNullOption && !string.IsNullOrEmpty(Placeholder);

    // Controlled vs uncontrolled (mirrors the pre-rebuild FlareSelect).
    private TValue? _internal;
    private TValue? _prevValue;
    private TValue[]? _singleSelection;
    private bool _seeded;
    private bool Controlled => ValueChanged.HasDelegate;
    private TValue? Current => Controlled ? Value : _internal;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        _state = new ComboboxState<TValue>(BuildPolicy());
        _state.Changed += OnStateChanged;
        _state.ScrollRequested += OnScrollRequested;
    }

    private Func<TValue, string>? _labelDelegate;
    private Func<TValue, bool>? _disabledDelegate;
    private Func<TValue, bool>? _pinnedDelegate;
    private Func<TValue, string>? _wrappedItemLabel;
    private Func<TValue, string>? _wrappedLabel;
    private ComboboxPolicy<TValue>? _policyCache;
    private Func<TValue, string>? _policyLabel;
    private Func<TValue, string>? _policyGroup;
    private Func<TValue, string, double>? _policyRank;
    private bool _policyFuzzy;

    // Keeps the policy delegate stable while ItemLabel is unchanged, and makes it a new identity when
    // the caller changes ItemLabel so the grouped/filtered projection refreshes for the new labels.
    private Func<TValue, string> SelectLabelForPolicy()
    {
        if (ItemLabel is null) return _labelDelegate ??= ResolveLabel;
        if (!ReferenceEquals(_wrappedItemLabel, ItemLabel) || _wrappedLabel is null)
        {
            _wrappedItemLabel = ItemLabel;
            var itemLabel = ItemLabel;
            _wrappedLabel = item => item is null
                ? (HasNullOption ? NullOption! : string.Empty)
                : itemLabel(item);
        }
        return _wrappedLabel;
    }

    private ComboboxPolicy<TValue> BuildPolicy()
    {
        var label = SelectLabelForPolicy();
        if (_policyCache is not null && ReferenceEquals(_policyLabel, label)
            && ReferenceEquals(_policyGroup, GroupBy) && ReferenceEquals(_policyRank, RankFunc)
            && _policyFuzzy == Fuzzy)
            return _policyCache;
        _policyLabel = label;
        _policyGroup = GroupBy;
        _policyRank = RankFunc;
        _policyFuzzy = Fuzzy;
        return _policyCache = ComboboxPolicy<TValue>.ForSingleSelect() with
        {
            Label = label,
            Group = GroupBy,
            ItemDisabled = _disabledDelegate ??= ResolveDisabled,
            Fuzzy = Fuzzy,
            RankScorer = RankFunc,
            Comparer = EqualityComparer<TValue>.Default,
            Pinned = _pinnedDelegate ??= IsNullOption,
            Searchable = true,
            ClearFilterOnSelect = true,
        };
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        UpdateFieldIdentifier(For);
        _state.SetPolicy(BuildPolicy());
        GuardNullOption();

        if (Controlled) _internal = Value;
        else if (!_seeded || !EqualityComparer<TValue?>.Default.Equals(Value, _prevValue)) { _internal = Value; _seeded = true; }
        _prevValue = Value;

        // The fragment delegate is new on every parent render; the cache compares its rendered frames
        // and returns the previous set without reparsing when the options did not change.
        _declared = DeclaredOptions.ParseOrNullCached<TValue>(ChildContent, ref _declaredCache, EqualityComparer<TValue>.Default);
        _state.SetSource(SourceItems());
        // With a null option "no value" IS a selection - the row renders checked - so an empty selection
        // set only means "nothing chosen" when there is no such row.
        if (Current is null && !HasNullOption)
        {
            _state.SetSelection(System.Array.Empty<TValue>());
        }
        else
        {
            _singleSelection ??= new TValue[1];
            _singleSelection[0] = Current!;
            _state.SetSelection(_singleSelection);
        }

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
            ReferenceEquals(Items, _sourceItemsCacheFor) && HasNullOption == _sourceNullOption)
            return _sourceCache;

        _sourceDeclared = declared;
        _sourceItemsCacheFor = Items;
        _sourceNullOption = HasNullOption;
        _sourceCache = WithNullOption(declared is not null
            ? declared.Values
            : Items is null ? System.Array.Empty<TValue>() : Items as IReadOnlyList<TValue> ?? Items.ToList());
        return _sourceCache;
    }

    private string ResolveLabel(TValue item)
    {
        if (item is null) return HasNullOption ? NullOption! : string.Empty;
        if (ItemLabel is not null) return ItemLabel(item);
        if (_declared is not null && _declared.Labels.TryGetValue(item, out var l)) return l;
        return item.ToString() ?? string.Empty;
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
            _editing = true;
            if (!_state.IsOpen) _state.Open(FocusStrategy.KeepSelected);
            _focusQueued = true;
        }
        else
        {
            _state.ToggleOpen();
        }
        _ = NotifyOpenAsync();
    }

    private async Task HandleKeyDownAsync(KeyboardEventArgs e)
    {
        if (Disabled || ReadOnly) return;
        switch (e.Key)
        {
            // An arrow on a closed select opens it; that transition reaches a bound Open like every other.
            case "ArrowDown": _state.MoveHighlight(1); await NotifyOpenAsync(); break;
            case "ArrowUp": _state.MoveHighlight(-1); await NotifyOpenAsync(); break;
            case "Home": if (_state.IsOpen && !Searchable) { ResetTypeaheadNow(); _state.HighlightFirst(); } else return; break;
            case "End": if (_state.IsOpen && !Searchable) { ResetTypeaheadNow(); _state.HighlightLast(); } else return; break;
            case "Enter":
                // Index, not the item: a null row (the NullOption) is a legitimate highlight and the
                // "is { } item" pattern would skip it.
                if (_state.IsOpen && _state.HighlightedIndex >= 0) await HandleSelectAsync(_state.HighlightedItem!);
                else if (!_state.IsOpen) { _state.Open(); await NotifyOpenAsync(); }
                break;
            case " ":
                if (Searchable) return; // space types a space in the search input
                if (_state.IsOpen && _state.HighlightedIndex >= 0) await HandleSelectAsync(_state.HighlightedItem!);
                else { _state.Open(); await NotifyOpenAsync(); }
                break;
            case "Escape":
                ResetTypeaheadNow();
                if (_state.IsOpen)
                {
                    _state.SetInput(string.Empty);
                    _state.Close();
                    _editing = false;
                    await NotifyOpenAsync();
                }
                break;
            case "Delete":
                // Keyboard clear for a Clearable select. In the searchable mode Delete with text in the
                // input edits that text, so only an empty input clears the selection.
                if (!_state.IsOpen && Clearable && Current is not null
                    && (!Searchable || string.IsNullOrEmpty(_state.Input)))
                    await HandleClearAsync();
                break;
            default:
                if (!Searchable && e.Key.Length == 1 && !char.IsControl(e.Key[0]))
                {
                    _state.TypeAhead(e.Key[0]);
                    ScheduleTypeaheadReset();
                    await NotifyOpenAsync();
                }
                else return;
                break;
        }
    }

    private async Task HandleClearAsync()
    {
        _state.SetInput(string.Empty);
        _editing = false;
        if (Current is not null) await CommitValueAsync(default);
    }

    private async Task HandleDismissAsync()
    {
        ResetTypeaheadNow();
        _editing = false;
        _state.SetInput(string.Empty);
        _state.Close();
        await NotifyOpenAsync();
    }

    private async Task CommitValueAsync(TValue? value)
    {
        _internal = value;
        await ValueChanged.InvokeAsync(value);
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
