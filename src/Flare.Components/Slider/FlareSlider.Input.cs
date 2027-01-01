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
using System.Globalization;

namespace Flare.Components;

// Input, step and value-commit handlers for FlareSlider.
public partial class FlareSlider
{
    private async Task HandleInput(ChangeEventArgs e)
    {
        if (TryParse(e, out var v))
        {
            await ValueChanged.InvokeAsync(Math.Clamp(v, _safeMin, _safeMax));
            NotifyEdit();
        }
    }

    private async Task HandleLowInput(ChangeEventArgs e)
    {
        if (TryParse(e, out var v))
        {
            // low handle cannot pass the high handle
            await ValueChanged.InvokeAsync(Math.Clamp(v, _safeMin, _effHigh));
            NotifyEdit();
        }
    }

    private async Task HandleHighInput(ChangeEventArgs e)
    {
        if (TryParse(e, out var v))
        {
            // high handle cannot drop below the low handle
            await ValueEndChanged.InvokeAsync(Math.Clamp(v, _effLow, _safeMax));
            NotifyEdit();
        }
    }

    // Moves to the adjacent step on the Min..Max grid instead of adding to the raw double: repeated
    // wheel notches with a fractional Step would otherwise accumulate representation noise (0.30000000000000004).
    private double StepOnGrid(double value, int direction)
    {
        var grid = Math.Round((value - _safeMin) / _safeStep, MidpointRounding.AwayFromZero) + direction;
        return Math.Round(_safeMin + grid * _safeStep, 12);
    }

    private async Task HandleWheel(WheelEventArgs e)
    {
        if (!MouseWheel || Disabled || e.DeltaY == 0) return;
        // Scroll up (DeltaY < 0) increases; scroll down decreases. One step per notch.
        var direction = e.DeltaY < 0 ? 1 : -1;
        if (Range && e.CtrlKey)
        {
            // Ctrl+wheel adjusts the high handle (ValueEnd); it cannot drop below the low handle.
            var next = Math.Clamp(StepOnGrid(ValueEnd, direction), _effLow, _safeMax);
            if (next == ValueEnd) return;
            await ValueEndChanged.InvokeAsync(next);
        }
        else
        {
            // Plain wheel adjusts Value; in range mode that is the low handle and it cannot pass the high one.
            var upper = Range ? _effHigh : _safeMax;
            var next = Math.Clamp(StepOnGrid(Value, direction), _safeMin, upper);
            if (next == Value) return;
            await ValueChanged.InvokeAsync(next);
        }
        NotifyEdit();
    }

    private static bool TryParse(ChangeEventArgs e, out double v) =>
        double.TryParse(e.Value?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out v);

    private void NotifyEdit()
    {
        if (EditContext is not null && For is not null)
            EditContext.NotifyFieldChanged(_fieldId);
    }
}
