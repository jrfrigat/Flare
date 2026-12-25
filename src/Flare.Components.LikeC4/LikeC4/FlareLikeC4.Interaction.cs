using Flare.Components.LikeC4;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components;

public partial class FlareLikeC4
{
    private async Task OnViewSelectAsync(string? viewId) => await ChangeViewAsync(viewId);

    private async Task OnFlowSelectAsync(string? flowId) => await ChangeFlowAsync(flowId);

    private async Task OnNodeClickAsync(LikeC4SceneNode node) =>
        await SelectAsync(new LikeC4Selection(LikeC4SelectionKind.Element, node.Id));

    private async Task OnNodeDoubleClickAsync(LikeC4SceneNode node) =>
        await ChangeFocusAsync(node.Id, remember: true, clearHistory: false);

    private async Task OnNodeKeyDownAsync(KeyboardEventArgs args, LikeC4SceneNode node)
    {
        if (args.Key is "Enter" or " ")
        {
            await OnNodeClickAsync(node);
        }
    }

    private async Task OnEdgeClickAsync(LikeC4SceneEdge edge)
    {
        if (edge.IsFlowStep && edge.StepIndex >= 0)
        {
            await SelectAsync(new LikeC4Selection(LikeC4SelectionKind.DynamicStep, Index: edge.StepIndex));
        }
        else
        {
            await SelectAsync(new LikeC4Selection(LikeC4SelectionKind.Relationship, Index: edge.Index));
        }
    }

    private async Task OnFlowStepClickAsync(int stepIndex) =>
        await SelectAsync(new LikeC4Selection(LikeC4SelectionKind.DynamicStep, Index: stepIndex));

    private async Task RevealElementAsync(string elementId)
    {
        if (string.IsNullOrWhiteSpace(elementId))
        {
            return;
        }

        await SelectAsync(new LikeC4Selection(LikeC4SelectionKind.Element, elementId));
        if (_view is not null)
        {
            await _view.RevealAsync(elementId);
        }
    }

    private async Task ClearSelectionAsync() => await SelectAsync(LikeC4Selection.None);

    private async Task FitFromToolbarAsync() => await FitAsync();

    private async Task ZoomAsync(int direction)
    {
        if (_view is not null)
        {
            await _view.StepZoomAsync(direction);
        }
    }

    private async Task SetBandAsync(int index)
    {
        if (index < 0 || index >= _levels.Count)
        {
            return;
        }

        _levelIndex = index;
        EnsureLayout();
        var targetZoom = LikeC4ZoomScale.TargetZoom(_levels, index);
        if (_view is not null)
        {
            await _view.SetBandAsync(targetZoom);
        }
        else
        {
            StateHasChanged();
        }
    }

    private Task ToggleLegendAsync()
    {
        _legendVisible = !_legendVisible;
        return Task.CompletedTask;
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs args)
    {
        if (args.Key.Length == 1 && char.IsAsciiDigit(args.Key[0]))
        {
            var level = args.Key[0] - '1';
            if (level >= 0 && level < _levels.Count)
            {
                await SetBandAsync(level);
            }

            return;
        }

        switch (args.Key)
        {
            case "f":
            case "F":
                await FitAsync();
                break;
            case "+":
            case "=":
                await ZoomAsync(1);
                break;
            case "-":
                await ZoomAsync(-1);
                break;
            case "Escape":
                if (_focusId is not null)
                {
                    await ClearFocusAsync();
                }
                else
                {
                    await ClearSelectionAsync();
                }

                break;
            case "[":
                await CycleFlowAsync(-1);
                break;
            case "]":
                await CycleFlowAsync(1);
                break;
        }
    }
}
