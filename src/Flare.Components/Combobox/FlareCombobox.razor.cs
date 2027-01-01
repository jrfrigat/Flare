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

namespace Flare.Components;

// Code-behind for FlareCombobox: parameters, filtering and engine wiring.
/// <summary>Single-value editable combo box over the shared field engine.</summary>
public partial class FlareCombobox<TValue>
{
    /// <summary>Currently selected value (supports <c>@bind-Value</c>).</summary>
    [Parameter] public TValue? Value { get; set; }

    /// <summary>Callback invoked when the selected value changes, enabling <c>@bind-Value</c>.</summary>
    [Parameter] public EventCallback<TValue?> ValueChanged { get; set; }

    /// <summary>Expression used to bind and validate the field against an <c>EditContext</c>.</summary>
    [Parameter] public Expression<Func<TValue?>>? For { get; set; }

    /// <summary>Callback invoked when the typed input text changes.</summary>
    [Parameter] public EventCallback<string?> InputValueChanged { get; set; }

    /// <summary>Static collection of items to filter locally when no <see cref="SearchFunc"/> is supplied.</summary>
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

    /// <summary>Async, cancelable search callback; when set it owns filtering and the engine shows its results as-is.</summary>
    [Parameter] public Func<string, CancellationToken, Task<IEnumerable<TValue>>>? SearchFunc { get; set; }

    /// <summary>Returns the display text for an item. When null, the declarative label or <c>ToString()</c> is used.</summary>
    [Parameter] public Func<TValue, string>? ItemText { get; set; }

    /// <summary>Custom render template for a dropdown option. Overrides the <see cref="ItemText"/> text.</summary>
    [Parameter] public RenderFragment<TValue>? ItemTemplate { get; set; }

    /// <summary>Returns the group label for an item; when non-null, options are grouped under headers.</summary>
    [Parameter] public Func<TValue, string>? GroupBy { get; set; }

    /// <summary>Returns whether an item is disabled (shown, never committable).</summary>
    [Parameter] public Func<TValue, bool>? ItemDisabled { get; set; }

    /// <summary>Ranks local matches by fuzzy relevance (via <see cref="FlareSearch"/>) instead of insertion order.</summary>
    [Parameter] public bool Fuzzy { get; set; }

    /// <summary>Custom relevance scorer <c>(item, query) =&gt; score</c> for local items; overrides <see cref="Fuzzy"/>.</summary>
    [Parameter] public Func<TValue, string, double>? RankFunc { get; set; }

    /// <summary>Allows committing a typed value not in the list (free typing). Requires <see cref="CustomValueFactory"/> for non-string values.</summary>
    [Parameter] public bool AllowsCustomValue { get; set; }

    /// <summary>Converts the typed text into a value when committing a custom entry. Defaults to identity for string values.</summary>
    [Parameter] public Func<string, TValue>? CustomValueFactory { get; set; }

    /// <summary>Invoked with the raw text when a custom (not-in-list) value is committed.</summary>
    [Parameter] public EventCallback<string> OnCustomValue { get; set; }

    /// <summary>Minimum number of typed characters before an async search runs. Default: 1.</summary>
    [Parameter] public int MinChars { get; set; } = 1;

    /// <summary>Maximum number of async results to display. Default: 10.</summary>
    [Parameter] public int MaxItems { get; set; } = 10;

    /// <summary>Milliseconds to wait after input before running an async search. Default: 300ms.</summary>
    [Parameter] public int DebounceMs { get; set; } = 300;

    /// <summary>Shows a clear button that resets the value and text. Default: true.</summary>
    [Parameter] public bool Clearable { get; set; } = true;

    /// <summary>Text shown in the dropdown when a query matches nothing. When null, falls back to the localized default.</summary>
    [Parameter] public string? NoResultsText { get; set; }

    /// <summary>Whether the dropdown is open (supports <c>@bind-Open</c>).</summary>
    [Parameter] public bool Open { get; set; }

    /// <summary>Callback invoked when the open state changes, enabling <c>@bind-Open</c>.</summary>
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }

    // Variant, Size and Typo are inherited from FlareFieldBase.

    /// <summary>Option count above which the dropdown virtualizes (when not grouped). Default: 50.</summary>
    [Parameter] public int VirtualThreshold { get; set; } = 50;

    /// <summary>
    /// Selects the virtualizer engine when the dropdown virtualizes. The default,
    /// <see cref="VirtualizationMode.Auto"/>, and <see cref="VirtualizationMode.ScrollWindow"/> use
    /// the measured scroll-driven window; <see cref="VirtualizationMode.Virtualize"/> forces the
    /// fixed-item virtualizer as an escape hatch.
    /// </summary>
    [Parameter] public VirtualizationMode VirtualMode { get; set; } = VirtualizationMode.Auto;

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.Autocomplete.Root;

    private ComboboxState<TValue> _state = default!;
    private FlareFieldChrome? _chrome;
    private FlarePopup? _popup;
    private ElementReference _controlEl;
    private ElementReference _inputRef;
    private readonly CancelScope _cts = new();
    private bool _searching;
    private bool _editing;             // input focused / user is editing the query
    private bool _wasOpen;             // tracks Open transitions for OpenChanged
    private DeclaredOptionSet<TValue>? _declared;
    private DeclaredOptions.DeclaredOptionsCache<TValue>? _declaredCache;
    private IReadOnlyList<TValue>? _sourceCache;
    private DeclaredOptionSet<TValue>? _sourceDeclared;
    private IEnumerable<TValue>? _sourceItemsCacheFor;

    private readonly string _controlId = $"flare-combobox-{Guid.NewGuid():N}";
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

    // Controlled vs uncontrolled: with @bind-Value the consumer owns the value; otherwise the component
    // keeps its own selection seeded from any one-way Value (mirrors FlareSelect).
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
    private ComboboxPolicy<TValue>? _policyCache;
    private Func<TValue, string>? _policyLabel;
    private Func<TValue, string>? _policyGroup;
    private Func<TValue, string, double>? _policyRank;
    private bool _policyFuzzy;
    private bool _policySearchable;

    private ComboboxPolicy<TValue> BuildPolicy()
    {
        var label = ItemText ?? (_labelDelegate ??= ResolveLabel);
        var searchable = SearchFunc is null;
        if (_policyCache is not null && ReferenceEquals(_policyLabel, label)
            && ReferenceEquals(_policyGroup, GroupBy) && ReferenceEquals(_policyRank, RankFunc)
            && _policyFuzzy == Fuzzy && _policySearchable == searchable)
            return _policyCache;
        _policyLabel = label;
        _policyGroup = GroupBy;
        _policyRank = RankFunc;
        _policyFuzzy = Fuzzy;
        _policySearchable = searchable;
        return _policyCache = ComboboxPolicy<TValue>.ForCombobox() with
        {
            Label = label,
            Group = GroupBy,
            ItemDisabled = _disabledDelegate ??= ResolveDisabled,
            Fuzzy = Fuzzy,
            RankScorer = RankFunc,
            Comparer = EqualityComparer<TValue>.Default,
            Searchable = searchable,
        };
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        UpdateFieldIdentifier(For);
        _state.SetPolicy(BuildPolicy());
        if (Disabled || ReadOnly)
        {
            _cts.Cancel();
            _searching = false;
            _state.Close();
        }

        // Controlled/uncontrolled value reconciliation.
        if (Controlled)
        {
            _internal = Value;
        }
        else if (!_seeded || !EqualityComparer<TValue?>.Default.Equals(Value, _prevValue))
        {
            _internal = Value;
            _seeded = true;
        }
        _prevValue = Value;

        // The fragment delegate is new on every parent render; the cache compares its rendered frames
        // and returns the previous set without reparsing when the options did not change.
        _declared = DeclaredOptions.ParseOrNullCached<TValue>(ChildContent, ref _declaredCache, EqualityComparer<TValue>.Default);
        if (SearchFunc is null) _state.SetSource(SourceItems());
        if (Current is null)
        {
            _state.SetSelection(System.Array.Empty<TValue>());
        }
        else
        {
            _singleSelection ??= new TValue[1];
            _singleSelection[0] = Current;
            _state.SetSelection(_singleSelection);
        }

        // Two-way Open is only honored when the consumer controls it (binds OpenChanged); otherwise the
        // open state is internal and must not be forced closed by an unbound Open=false on every re-render.
        if (OpenChanged.HasDelegate && Open != _state.IsOpen)
        {
            if (Open) _state.Open(); else _state.Close();
        }

        // Keep the closed display showing the selected label (the interactive query is untouched while editing).
        if (!_editing)
            _state.SetInputSilent(Current is not null ? ResolveLabel(Current) : string.Empty);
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

    private string ResolveLabel(TValue item)
    {
        if (ItemText is not null) return ItemText(item);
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


    private async Task HandleFocus()
    {
        if (Disabled || ReadOnly) return;
        _editing = true;
        _state.SetInput(string.Empty);
        if (!_state.IsOpen) _state.Open(FocusStrategy.First);
        await NotifyOpenAsync();
    }

    // The chevron's own action. Closing goes through the dismiss path rather than a bare Close() so a
    // typed custom value is committed and an abandoned query reverts - exactly as clicking away does.
    private async Task ToggleOpenAsync()
    {
        if (Disabled || ReadOnly) return;

        if (_state.IsOpen)
        {
            await HandleDismissAsync();
        }
        else
        {
            await HandleFocus();
        }

        // The button is not a tab stop and mousedown was prevented, so focus never moved; put it on the
        // input anyway for the case where it was somewhere else entirely.
        try { await _inputRef.FocusAsync(); }
        catch (Microsoft.JSInterop.JSException) { }
        catch (InvalidOperationException) { }
    }

    private async Task HandleInputAsync(ChangeEventArgs e)
    {
        if (ReadOnly) return;
        _editing = true;
        var text = e.Value?.ToString() ?? string.Empty;
        _state.SetInput(text);
        await InputValueChanged.InvokeAsync(text);

        if (SearchFunc is not null)
            await RunSearchAsync(text);
    }

    private async Task RunSearchAsync(string text)
    {
        var token = _cts.Next();
        if (text.Length < MinChars)
        {
            _state.SetSource(System.Array.Empty<TValue>());
            _searching = false;
            return;
        }

        _searching = true;
        StateHasChanged();
        try
        {
            if (DebounceMs > 0) await Task.Delay(DebounceMs, token);
            if (token.IsCancellationRequested) return;

            var results = await SearchFunc!(text, token);
            if (token.IsCancellationRequested) return;

            _state.SetSource(results.Take(MaxItems).ToList());
            if (!_state.IsOpen) _state.Open(FocusStrategy.First); else _state.HighlightFirst();
            await NotifyOpenAsync();
        }
        catch (OperationCanceledException) { }
        finally
        {
            if (!token.IsCancellationRequested)
            {
                _searching = false;
                StateHasChanged();
            }
        }
    }

    private void HandleHover(int index) => _state.HighlightAt(index);

    private async Task HandleSelectAsync(TValue item)
    {
        var result = _state.Commit(item);
        if (result.ChangedSelection)
        {
            _state.SetInputSilent(ResolveLabel(item));
            await CommitValueAsync(item);
        }
        await NotifyOpenAsync();
    }

    private async Task HandleKeyDownAsync(KeyboardEventArgs e)
    {
        if (Disabled || ReadOnly) return;
        switch (e.Key)
        {
            case "ArrowDown": _state.MoveHighlight(1); await NotifyOpenAsync(); break;
            case "ArrowUp": _state.MoveHighlight(-1); await NotifyOpenAsync(); break;
            case "Enter":
                if (_state.IsOpen && _state.HighlightedIndex >= 0)
                    await HandleSelectAsync(_state.HighlightedItem!);
                else
                    await TryCommitCustomAsync();
                break;
            case "Escape":
                _cts.Cancel();
                _searching = false;
                if (_state.IsOpen) { _state.Close(); RevertDisplay(); }
                await NotifyOpenAsync();
                break;
            default:
                return; // let Home/End/Backspace/typing act on the input text
        }
    }

    private async Task HandleClearAsync()
    {
        _cts.Cancel();
        _searching = false;
        _state.SetInputSilent(string.Empty);
        _state.Close();
        _editing = false;
        if (Current is not null) await CommitValueAsync(default);
        await NotifyOpenAsync();
        try { await _inputRef.FocusAsync(); } catch (Microsoft.JSInterop.JSException) { } catch (InvalidOperationException) { }
    }

    private async Task HandleDismissAsync()
    {
        _cts.Cancel();
        _searching = false;
        _editing = false;
        // Reconcile the typed text: commit a custom value, or revert to the selected label.
        if (AllowsCustomValue && !string.IsNullOrWhiteSpace(_state.Input) && !MatchesCurrent())
            await TryCommitCustomAsync();
        else
            RevertDisplay();
        _state.Close();
        await NotifyOpenAsync();
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        _cts.Dispose();
        if (_state is not null)
        {
            _state.Changed -= OnStateChanged;
            _state.ScrollRequested -= OnScrollRequested;
        }
        await base.DisposeAsync();
    }
}
