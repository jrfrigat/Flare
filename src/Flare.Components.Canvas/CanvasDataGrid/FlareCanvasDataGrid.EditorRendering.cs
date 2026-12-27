using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components;

// Typed editor rendering for the overlay layer: the same editors the DOM grid puts in an edited
// cell, bound to the row's string buffer. The buffer itself is the callback receiver, so typing
// updates the buffer without marking the grid for re-render - the Flare editor owns its displayed
// value, and the grid renders only when an edit opens, commits or the edited rows change.
public partial class FlareCanvasDataGrid<TItem>
{
    private RenderFragment RenderTypedEditor(CanvasGridColumn<TItem> column, Dictionary<string, string> buffer)
        => builder => BuildTypedEditor(builder, column, buffer);

    private void BuildTypedEditor(RenderTreeBuilder builder, CanvasGridColumn<TItem> column, Dictionary<string, string> buffer)
    {
        var key = column.Title;
        var current = buffer.TryGetValue(key, out var value) ? value : string.Empty;
        switch (ResolveType(column))
        {
            case ColumnDataType.Boolean:
                builder.OpenComponent<FlareCheckbox<bool>>(0);
                builder.AddAttribute(1, "Value", string.Equals(current, "true", StringComparison.OrdinalIgnoreCase));
                builder.AddAttribute(2, "ValueChanged", EventCallback.Factory.Create<bool>(buffer, flag => buffer[key] = flag ? "true" : "false"));
                builder.CloseComponent();
                break;
            case ColumnDataType.Enum:
                builder.OpenComponent<FlareSelect<string>>(0);
                builder.AddAttribute(1, "Items", DistinctValues(column.Key).ToList());
                builder.AddAttribute(2, "Value", current);
                builder.AddAttribute(3, "ValueChanged", EventCallback.Factory.Create<string?>(buffer, selected => buffer[key] = selected ?? string.Empty));
                builder.AddAttribute(4, "Size", EditorSize);
                builder.CloseComponent();
                break;
            case ColumnDataType.Number:
                BuildEditField(builder, buffer, key, "number");
                break;
            case ColumnDataType.Date:
                BuildDateEditor(builder, buffer, key, current);
                break;
            case ColumnDataType.DateTime:
                BuildDateTimeEditor(builder, buffer, key, current);
                break;
            case ColumnDataType.Time:
                BuildTimeEditor(builder, buffer, key, current);
                break;
            default:
                BuildEditField(builder, buffer, key, "text");
                break;
        }
    }

    private void BuildDateEditor(RenderTreeBuilder builder, Dictionary<string, string> buffer, string key, string current)
    {
        var value = DateOnly.TryParseExact(current, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : (DateOnly?)null;
        builder.OpenComponent<FlareDatePicker>(0);
        builder.AddAttribute(1, "Value", value);
        builder.AddAttribute(2, "ValueChanged", EventCallback.Factory.Create<DateOnly?>(buffer,
            picked => buffer[key] = picked?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty));
        builder.AddAttribute(3, "Size", EditorSize);
        builder.CloseComponent();
    }

    private void BuildDateTimeEditor(RenderTreeBuilder builder, Dictionary<string, string> buffer, string key, string current)
    {
        var value = DateTime.TryParseExact(current, "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? new DateTimeOffset(date)
            : (DateTimeOffset?)null;
        builder.OpenComponent<FlareDateTimePicker>(0);
        builder.AddAttribute(1, "Value", value);
        builder.AddAttribute(2, "ValueChanged", EventCallback.Factory.Create<DateTimeOffset?>(buffer,
            picked => buffer[key] = picked?.DateTime.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture) ?? string.Empty));
        builder.AddAttribute(3, "Size", EditorSize);
        builder.CloseComponent();
    }

    private void BuildTimeEditor(RenderTreeBuilder builder, Dictionary<string, string> buffer, string key, string current)
    {
        var value = TimeOnly.TryParseExact(current, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time)
            ? time
            : (TimeOnly?)null;
        builder.OpenComponent<FlareTimePicker>(0);
        builder.AddAttribute(1, "Value", value);
        builder.AddAttribute(2, "ValueChanged", EventCallback.Factory.Create<TimeOnly?>(buffer,
            picked => buffer[key] = picked?.ToString("HH:mm", CultureInfo.InvariantCulture) ?? string.Empty));
        builder.AddAttribute(3, "Size", EditorSize);
        builder.CloseComponent();
    }

    private void BuildEditField(RenderTreeBuilder builder, Dictionary<string, string> buffer, string key, string inputType)
    {
        builder.OpenComponent<FlareField<string>>(0);
        builder.AddAttribute(1, "Value", buffer.TryGetValue(key, out var value) ? value : string.Empty);
        builder.AddAttribute(2, "ValueChanged", EventCallback.Factory.Create<string?>(buffer, typed => buffer[key] = typed ?? string.Empty));
        builder.AddAttribute(3, "Immediate", true);
        builder.AddAttribute(4, "Size", EditorSize);
        builder.AddAttribute(5, "Type", inputType);
        builder.CloseComponent();
    }
}
