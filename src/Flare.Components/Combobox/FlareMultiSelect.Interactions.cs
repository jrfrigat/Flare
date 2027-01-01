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

// Typeahead, input and keyboard handlers for FlareMultiSelect.
public partial class FlareMultiSelect<TValue>
{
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
        _state.SetInput(e.Value?.ToString() ?? string.Empty);
        if (!_state.IsOpen) _state.Open(FocusStrategy.First);
        await NotifyOpenAsync();
    }

    private async Task HandleSelectAsync(TValue item)
    {
        var result = _state.Commit(item);
        if (result.ChangedSelection) await PushValuesAsync();
        else if (result.RejectedForMax) await OnMaxSelectionsReached.InvokeAsync();
    }

    private async Task RemoveOneAsync(TValue item)
    {
        if (_state.Deselect(item)) await PushValuesAsync();
    }

    private async Task ToggleSelectAllAsync()
    {
        _state.ToggleSelectAll();
        await PushValuesAsync();
    }

    private async Task HandleKeyDownAsync(KeyboardEventArgs e)
    {
        if (Disabled || ReadOnly) return;
        if (ShowSelectAll && _state.IsOpen && (e.CtrlKey || e.MetaKey)
            && string.Equals(e.Key, "a", StringComparison.OrdinalIgnoreCase))
        {
            await ToggleSelectAllAsync();
            return;
        }
        switch (e.Key)
        {
            // An arrow on a closed select opens it; that transition reaches a bound Open like every other.
            case "ArrowDown": _state.MoveHighlight(1); await NotifyOpenAsync(); break;
            case "ArrowUp": _state.MoveHighlight(-1); await NotifyOpenAsync(); break;
            case "Home": if (_state.IsOpen && !Searchable) { ResetTypeaheadNow(); _state.HighlightFirst(); } else return; break;
            case "End": if (_state.IsOpen && !Searchable) { ResetTypeaheadNow(); _state.HighlightLast(); } else return; break;
            case "Enter":
            case " ":
                if (e.Key == " " && Searchable) return;
                if (_state.IsOpen && _state.HighlightedIndex >= 0) await HandleSelectAsync(_state.HighlightedItem!);
                else { _state.Open(); await NotifyOpenAsync(); }
                break;
            case "Backspace":
                if (Searchable && string.IsNullOrEmpty(_state.Input) && _selected.Count > 0)
                    await RemoveOneAsync(_selected[^1]);
                else return;
                break;
            case "Escape":
                ResetTypeaheadNow();
                if (_state.IsOpen)
                {
                    _state.SetInput(string.Empty);
                    _state.Close();
                    await NotifyOpenAsync();
                }
                break;
            case "Delete":
                // Keyboard clear for a Clearable multiselect: Delete drops every value at once; Backspace
                // above still removes one chip. In the searchable mode Delete with text in the input edits
                // that text, so only an empty input clears the selection.
                if (!_state.IsOpen && Clearable && _selected.Count > 0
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
}
