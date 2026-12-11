using Microsoft.AspNetCore.Components;

namespace Flare.Components;

/// <summary>
/// A text-like field for a <see cref="FlareDataGrid{TItem}"/> filter cell. The component owns the draft
/// text and waits <see cref="DebounceMs"/> after the last keystroke before raising
/// <see cref="ValueChanged"/>, so typing re-renders this field only and the grid applies the filter
/// once per pause.
/// </summary>
/// <remarks>
/// An external <see cref="Value"/> change - clearing all filters, applying a preset, the imperative
/// filter API - wins over a pending draft, so the field can never show text the grid no longer holds.
/// <see cref="DebounceMs"/> of zero or less raises the change synchronously on every input event.
/// </remarks>
public partial class DataGridFilterInput
{
    /// <summary>Current filter text, owned by the grid.</summary>
    [Parameter] public string? Value { get; set; }

    /// <summary>Raised with the text once the debounce elapses (or immediately when it is zero).</summary>
    [Parameter] public EventCallback<string?> ValueChanged { get; set; }

    /// <summary>HTML input type: <c>text</c>, <c>number</c> or <c>date</c>.</summary>
    [Parameter] public string Type { get; set; } = "text";

    /// <summary>Field height step from the shared size ramp.</summary>
    [Parameter] public FlareSize Size { get; set; } = FlareSize.Sm;

    /// <summary>Placeholder text; pass null for a date field.</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>Quiet period in milliseconds after the last keystroke; zero or less applies instantly.</summary>
    [Parameter] public int DebounceMs { get; set; } = 300;

    /// <inheritdoc />
    protected override string ComponentCssClass => string.Empty;

    [CascadingParameter] private IFlareSizeContext? SizeContext { get; set; }

    private FlareSize EffectiveSize => ResolveSize(Size, SizeContext);

    private string _text = "";
    private string? _lastValueSeen;
    private string? _lastCommitted;
    private bool _initialized;
    private bool _pending;
    private Timer? _timer;
    private bool _disposed;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (!_initialized)
        {
            _initialized = true;
            _text = Value ?? "";
            _lastValueSeen = Value;
            _lastCommitted = Value;
            return;
        }

        if (Value == _lastValueSeen) return;
        _lastValueSeen = Value;

        // The parent echoing back the value this field just sent is not an external change; an actual
        // external change replaces a pending draft rather than leaving stale text in the box.
        if (Value == _lastCommitted) return;
        _text = Value ?? "";
        _lastCommitted = Value;
        _pending = false;
        _timer?.Change(Timeout.Infinite, Timeout.Infinite);
    }

    private async Task OnInput(string? value)
    {
        _text = value ?? "";
        _pending = true;
        if (DebounceMs <= 0)
        {
            await CommitAsync();
            return;
        }

        _timer ??= new Timer(_ => _ = InvokeAsync(CommitAsync));
        _timer.Change(DebounceMs, Timeout.Infinite);
    }

    private async Task CommitAsync()
    {
        if (_disposed || !_pending) return;
        _pending = false;
        _lastCommitted = _text;
        await ValueChanged.InvokeAsync(_text);
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        _disposed = true;
        _timer?.Dispose();
        await base.DisposeAsync();
    }
}
