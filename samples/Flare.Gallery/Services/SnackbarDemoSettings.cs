using Flare.Abstractions;

namespace Flare.Gallery.Services;

/// <summary>
/// Lets the snackbar demo drive the global <c>FlareSnackbarProvider</c>, which lives in the layout and
/// cannot take parameters from a page. A second provider is not an option: every provider subscribes
/// to the same snackbar service, so two of them would render each message twice.
/// </summary>
public sealed class SnackbarDemoSettings
{
    /// <summary>Position of the gallery provider; the library default until the demo changes it.</summary>
    public SnackbarPosition Position { get; private set; } = SnackbarPosition.BottomCenter;

    /// <summary>Maximum visible messages; the library default until the demo changes it.</summary>
    public int MaxVisible { get; private set; } = 5;

    /// <summary>Raised after a value changes so the layout can re-render the provider.</summary>
    public event Action? Changed;

    /// <summary>Sets both values and notifies subscribers. No-op when nothing changed.</summary>
    public void Set(SnackbarPosition position, int maxVisible)
    {
        if (position == Position && maxVisible == MaxVisible) return;
        Position = position;
        MaxVisible = maxVisible;
        Changed?.Invoke();
    }

    /// <summary>Returns the provider to the library defaults so a demo choice does not leak to other pages.</summary>
    public void Reset() => Set(SnackbarPosition.BottomCenter, 5);
}
