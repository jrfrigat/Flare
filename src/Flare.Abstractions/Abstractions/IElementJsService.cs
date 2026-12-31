using Microsoft.AspNetCore.Components;

namespace Flare.Components.Services;

/// <summary>An element's viewport rectangle plus the viewport size, used to position fixed popups.</summary>
/// <param name="Top">Distance from the viewport top to the element's top edge (px).</param>
/// <param name="Bottom">Distance from the viewport top to the element's bottom edge (px).</param>
/// <param name="Left">Distance from the viewport left to the element's left edge (px).</param>
/// <param name="Width">The element's width (px).</param>
/// <param name="ViewportHeight">The viewport height (px).</param>
/// <param name="ViewportWidth">The viewport width (px).</param>
public readonly record struct ElementBounds(
    double Top, double Bottom, double Left, double Width, double ViewportHeight, double ViewportWidth);

/// <summary>
/// Typed JS-interop for small DOM helpers backed by the global <c>flare-components.js</c> bundle:
/// focusing an input and measuring an element's viewport bounds. Inject instead of calling
/// <see cref="Microsoft.JSInterop.IJSRuntime"/> directly.
/// </summary>
public interface IElementJsService
{
    /// <summary>Focuses <paramref name="element"/> and selects its contents (e.g. an OTP digit input).</summary>
    ValueTask FocusAndSelectAsync(ElementReference element);

    /// <summary>Selects (highlights) all the text in <paramref name="element"/> without moving focus elsewhere.</summary>
    ValueTask SelectAsync(ElementReference element);

    /// <summary>Removes focus from <paramref name="element"/> (programmatic blur).</summary>
    ValueTask BlurAsync(ElementReference element);

    /// <summary>Activates <paramref name="element"/> as a real click does - for a link that means the
    /// browser's own navigation, including its <c>target</c>, <c>rel</c> and <c>download</c>.
    /// <para>
    /// Defaults to <see cref="NotSupportedException"/> rather than a silent no-op: a caller that offers a
    /// fallback must be able to take it instead of believing the element was clicked.
    /// </para>
    /// </summary>
    ValueTask ClickAsync(ElementReference element) => throw new NotSupportedException(
        "This JS adapter cannot click an element; the caller falls back to its own activation path.");

    /// <summary>Focuses <paramref name="element"/> and selects the character range [<paramref name="start"/>, <paramref name="end"/>).</summary>
    ValueTask SelectRangeAsync(ElementReference element, int start, int end);

    /// <summary>The current caret/selection of a text control as <c>[start, end)</c>, or <c>null</c> when the
    /// element is not a text control. Read before a masked field rewrites its text, so the caret can be put
    /// back on the segment the user was editing.</summary>
    ValueTask<int[]?> GetSelectionAsync(ElementReference element);

    /// <summary>The selection of the input event that produced <paramref name="raw"/>: the browser records
    /// it synchronously at the event, so a later render or keystroke cannot move the answer. Falls back to
    /// the live selection when no matching event was recorded.</summary>
    ValueTask<int[]?> GetInputSelectionAsync(ElementReference element, string raw) =>
        GetSelectionAsync(element);

    /// <summary>Writes <paramref name="value"/> to <paramref name="element"/> when the DOM differs from it and,
    /// only while the element has focus, puts the caret at <c>[start, end)</c>; focus is never moved. Blazor
    /// skips the DOM update when the rendered text equals the previous text, so a field that rewrites its
    /// value on input uses this to keep the DOM in step.</summary>
    ValueTask SetValueAndCaretAsync(ElementReference element, string value, int start, int end);

    /// <summary>Like <see cref="SetValueAndCaretAsync"/>, but skipped when the control's current text is
    /// neither <paramref name="expectedRaw"/> nor <paramref name="value"/>: the user typed again after this
    /// restore was scheduled, so applying the older text or caret would clobber the newer edit.</summary>
    ValueTask SetValueAndCaretIfCurrentAsync(ElementReference element, string expectedRaw, string value, int start, int end) =>
        SetValueAndCaretAsync(element, value, start, end);

    /// <summary>Returns the element's viewport rectangle and the current viewport size.</summary>
    ValueTask<ElementBounds> GetBoundsAsync(ElementReference element);

    /// <summary>Synchronizes centered time columns and binds wheel/scroll selection to a .NET receiver.
    /// The receiver implements SelectColumn(column, value, generation). Implementations without browser input may do nothing.</summary>
    ValueTask SyncTimeColumnsAsync(ElementReference element, object receiver, int generation) => ValueTask.CompletedTask;

    /// <summary>Removes time-column listeners, observers and pending selection callbacks.</summary>
    ValueTask ReleaseTimeColumnsAsync(ElementReference element) => ValueTask.CompletedTask;
}
