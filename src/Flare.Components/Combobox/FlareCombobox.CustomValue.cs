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

// Custom-value commit helpers for FlareCombobox.
public partial class FlareCombobox<TValue>
{
    private async Task TryCommitCustomAsync()
    {
        var text = _state.Input;
        if (!AllowsCustomValue || string.IsNullOrWhiteSpace(text))
        {
            if (_state.IsOpen) _state.Close();
            RevertDisplay();
            await NotifyOpenAsync();
            return;
        }

        if (!TryCreateCustom(text, out var custom) || custom is null)
        {
            RevertDisplay();
            return;
        }

        _state.SetInputSilent(ResolveLabel(custom));
        _state.Close();
        await CommitValueAsync(custom);
        await OnCustomValue.InvokeAsync(text);
        await NotifyOpenAsync();
    }

    private bool TryCreateCustom(string text, out TValue? custom)
    {
        custom = default;
        if (CustomValueFactory is not null)
        {
            custom = CustomValueFactory(text);
            return true;
        }
        if (typeof(TValue) == typeof(string))
        {
            custom = (TValue)(object)text;
            return true;
        }
        return false; // non-string custom values require a factory
    }

    private bool MatchesCurrent() =>
        Current is not null && string.Equals(ResolveLabel(Current), _state.Input, StringComparison.Ordinal);

    private void RevertDisplay() =>
        _state.SetInputSilent(Current is not null ? ResolveLabel(Current) : string.Empty);

    private async Task CommitValueAsync(TValue? value)
    {
        _internal = value;
        _editing = false;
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
}
