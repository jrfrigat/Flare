using System.Diagnostics.CodeAnalysis;
using Flare.Abstractions;
using Microsoft.AspNetCore.Components;

namespace Flare.Infrastructure;

/// <summary>Default <see cref="Flare.Abstractions.IDialogService"/> backed by a host dialog component.</summary>
public sealed class DialogService : IDialogService
{
    // Confirm/alert requests in call order; the head is the one on screen.
    private readonly Queue<(DialogRequest Request, TaskCompletionSource<bool?> Tcs)> _pending = new();
    private readonly List<FlareDialogInstance> _openDialogs = [];

    /// <summary>
    /// The request currently awaiting a response, or null when no dialog is open. Requests made while one
    /// is open wait their turn and become current, in call order, as each is answered.
    /// </summary>
    public DialogRequest? Current => _pending.TryPeek(out var head) ? head.Request : null;
    /// <summary>The component dialogs currently open, in display order.</summary>
    public IReadOnlyList<FlareDialogInstance> OpenDialogs => _openDialogs;
    /// <summary>Raised when the pending request changes so the host can re-render.</summary>
    public event Action? OnStateChanged;

    private Task<bool?> Show(DialogRequest request)
    {
        var tcs = new TaskCompletionSource<bool?>();
        _pending.Enqueue((request, tcs));
        // A queued request changes nothing on screen until the ones before it are answered.
        if (_pending.Count == 1)
            OnStateChanged?.Invoke();
        return tcs.Task;
    }

    /// <summary>
    /// Shows a confirm dialog; resolves true=confirmed, false=cancelled, null=dismissed (scrim click,
    /// Escape or navigation).
    /// </summary>
    public Task<bool?> ConfirmAsync(string title, string message,
        string? confirmLabel = null, string? cancelLabel = null)
        => Show(new(title, message, confirmLabel, cancelLabel, ShowCancel: true));

    /// <summary>Shows an alert dialog with a single close button.</summary>
    public async Task AlertAsync(string title, string message, string? closeLabel = null)
        => await Show(new(title, message, closeLabel, string.Empty, ShowCancel: false));

    /// <summary>Opens a component dialog and awaits its result.</summary>
    public Task<DialogResult> ShowAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TComponent>(string? title = null,
        DialogParameters? parameters = null, DialogOptions? options = null)
        where TComponent : IComponent
    {
        // Note: DialogReference.Result is the awaitable Task, not a blocking Task.Result.
        DialogReference reference = Show<TComponent>(title, parameters, options);
        return reference.Result;
    }

    /// <summary>Opens a component dialog and returns a handle whose result can be awaited.</summary>
    public DialogReference Show<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TComponent>(string? title = null,
        DialogParameters? parameters = null, DialogOptions? options = null)
        where TComponent : IComponent
    {
        var instance = new FlareDialogInstance(
            Guid.NewGuid(),
            typeof(TComponent),
            title,
            parameters ?? new DialogParameters(),
            options ?? new DialogOptions(),
            Remove);
        _openDialogs.Add(instance);
        OnStateChanged?.Invoke();
        return new DialogReference(instance);
    }

    /// <summary>Opens a component dialog presented as a bottom sheet and awaits its result.</summary>
    public Task<DialogResult> ShowSheetAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TComponent>(string? title = null,
        DialogParameters? parameters = null, DialogOptions? options = null)
        where TComponent : IComponent
    {
        // Copy the caller's options (never mutate a shared/Default instance) and force the sheet
        // presentation with a grabber. For a grabber-less sheet, call ShowAsync with
        // Position = Bottom and ShowGrabber = false instead.
        var sheet = options is null
            ? new DialogOptions { Position = DialogPosition.Bottom, ShowGrabber = true }
            : new DialogOptions
            {
                Size = options.Size,
                AriaLabel = options.AriaLabel,
                CloseOnScrimClick = options.CloseOnScrimClick,
                CloseOnEsc = options.CloseOnEsc,
                Divider = options.Divider,
                PanelClass = options.PanelClass,
                ScrimClass = options.ScrimClass,
                ShowCloseButton = options.ShowCloseButton,
                CloseOnNavigation = options.CloseOnNavigation,
                BeforeClose = options.BeforeClose,
                TitleProvider = options.TitleProvider,
                HeaderContent = options.HeaderContent,
                ShowGrabber = true,
                Position = DialogPosition.Bottom,
            };
        return ShowAsync<TComponent>(title, parameters, sheet);
    }

    // Called by a FlareDialogInstance when it closes (button, scrim, Escape, or programmatic close).
    private void Remove(FlareDialogInstance instance)
    {
        if (_openDialogs.Remove(instance))
            OnStateChanged?.Invoke();
    }

    /// <summary>Completes the current request with the user's choice and brings up the next queued one.</summary>
    public void Respond(bool? confirmed)
    {
        if (!_pending.TryDequeue(out var answered))
            return;
        OnStateChanged?.Invoke();
        answered.Tcs.TrySetResult(confirmed);
    }
}
