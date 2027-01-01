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

// Open, input and selection handlers for FlareSelect.
public partial class FlareSelect<TValue>
{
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
            if (Searchable) { _editing = true; _focusQueued = true; }
            _state.Open(FocusStrategy.KeepSelected);
            await NotifyOpenAsync();
        }
    }

    private void OnInputFocus()
    {
        if (Disabled || ReadOnly) return;
        _editing = true;
        if (!_state.IsOpen) _state.Open(FocusStrategy.KeepSelected);
        _ = NotifyOpenAsync();
    }

    private void HandleHover(int index) => _state.HighlightAt(index);

    private void ResetTypeaheadNow()
    {
        _typeaheadCts.Cancel();
        _state.ResetTypeahead();
    }

    private void ScheduleTypeaheadReset()
    {
        var token = _typeaheadCts.Next();
        _ = ResetTypeaheadAfterAsync(token);
    }

    private async Task ResetTypeaheadAfterAsync(CancellationToken token)
    {
        try { await Task.Delay(_state.Policy.TypeaheadResetMs, token); }
        catch (TaskCanceledException) { return; }
        if (!token.IsCancellationRequested) await InvokeAsync(_state.ResetTypeahead);
    }

    private async Task HandleInputAsync(ChangeEventArgs e)
    {
        if (ReadOnly) return;
        ResetTypeaheadNow();
        _editing = true;
        _state.SetInput(e.Value?.ToString() ?? string.Empty);
        if (!_state.IsOpen) _state.Open(FocusStrategy.First);
        await NotifyOpenAsync();
    }

    private async Task HandleSelectAsync(TValue item)
    {
        var result = _state.Commit(item);
        if (result.ChangedSelection)
        {
            _editing = false;
            await CommitValueAsync(item);
        }
        await NotifyOpenAsync();
    }
}
