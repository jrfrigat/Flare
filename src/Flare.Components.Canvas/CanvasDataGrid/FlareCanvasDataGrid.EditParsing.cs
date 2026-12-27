using System.Globalization;

namespace Flare.Components;

// Edit seeds and typed parsing for the edit buffers: round-trip-safe invariant strings for values,
// and culture-aware parsing back to the column's value type.
public partial class FlareCanvasDataGrid<TItem>
{
    private string EditSeed(CanvasGridColumn<TItem> column, TItem item)
    {
        var raw = column.GetValue(item);
        if (raw is null) return string.Empty;
        return ResolveType(column) switch
        {
            ColumnDataType.Boolean => raw is bool flag ? (flag ? "true" : "false") : raw.ToString() ?? string.Empty,
            ColumnDataType.Number => raw is IFormattable number ? number.ToString(null, CultureInfo.InvariantCulture) : raw.ToString() ?? string.Empty,
            ColumnDataType.Date => AsDateTime(raw)?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? raw.ToString() ?? string.Empty,
            ColumnDataType.DateTime => AsDateTime(raw)?.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture) ?? raw.ToString() ?? string.Empty,
            ColumnDataType.Time => AsTime(raw)?.ToString(@"hh\:mm", CultureInfo.InvariantCulture) ?? raw.ToString() ?? string.Empty,
            _ => raw.ToString() ?? string.Empty,
        };
    }

    private static DateTime? AsDateTime(object raw) => raw switch
    {
        DateTime date => date,
        DateTimeOffset offset => offset.DateTime,
        DateOnly only => only.ToDateTime(TimeOnly.MinValue),
        _ => null,
    };

    private static TimeSpan? AsTime(object raw) => raw switch
    {
        TimeOnly only => only.ToTimeSpan(),
        TimeSpan span => span,
        DateTime date => date.TimeOfDay,
        _ => null,
    };

    internal static bool TryParseEditedValue(CanvasGridColumn<TItem> column, object? oldValue, string text, out object? result)
    {
        result = null;
        var target = oldValue?.GetType() ?? DefaultClrType(column.Type);
        if (target == typeof(string))
        {
            result = text;
            return true;
        }
        if (text.Length == 0)
        {
            if (oldValue is null || !target.IsValueType || Nullable.GetUnderlyingType(target) is not null)
            {
                result = null;
                return true;
            }
            return false;
        }

        target = Nullable.GetUnderlyingType(target) ?? target;
        try
        {
            if (target == typeof(bool))
            {
                if (!TryParseBool(text, out var flag)) return false;
                result = flag;
                return true;
            }
            if (target == typeof(DateOnly))
            {
                if (!DateOnly.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var dateOnly)
                    && !DateOnly.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateOnly))
                    return false;
                result = dateOnly;
                return true;
            }
            if (target == typeof(DateTime))
            {
                if (!DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var dateTime)
                    && !DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
                    return false;
                result = dateTime;
                return true;
            }
            if (target == typeof(DateTimeOffset))
            {
                if (!DateTimeOffset.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var offset)
                    && !DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out offset))
                    return false;
                result = offset;
                return true;
            }
            if (target == typeof(TimeOnly))
            {
                if (!TimeOnly.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var timeOnly)
                    && !TimeOnly.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out timeOnly))
                    return false;
                result = timeOnly;
                return true;
            }
            if (target == typeof(TimeSpan))
            {
                if (!TimeSpan.TryParse(text, CultureInfo.CurrentCulture, out var span)
                    && !TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out span))
                    return false;
                result = span;
                return true;
            }
            if (target == typeof(Guid))
            {
                if (!Guid.TryParse(text, out var guid)) return false;
                result = guid;
                return true;
            }
            if (target.IsEnum)
            {
                if (!Enum.TryParse(target, text, ignoreCase: true, out var enumValue)) return false;
                result = enumValue;
                return true;
            }
            if (typeof(IConvertible).IsAssignableFrom(target))
            {
                if (TryChangeType(text, target, CultureInfo.CurrentCulture, out result)) return true;
                if (TryChangeType(text, target, CultureInfo.InvariantCulture, out result)) return true;
                return false;
            }
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException or ArgumentException)
        {
            return false;
        }
        result = text;
        return true;
    }

    // Parses through Convert with one culture, absorbing the conversion failures the caller treats as
    // a rejected edit. A second attempt in the invariant culture makes invariant text (which the
    // editor opens with for numbers and dates) editable under a comma-decimal culture too.
    private static bool TryChangeType(string text, Type target, CultureInfo culture, out object? result)
    {
        try
        {
            result = Convert.ChangeType(text, target, culture);
            return true;
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException or ArgumentException)
        {
            result = null;
            return false;
        }
    }

    private static Type DefaultClrType(ColumnDataType type) => type switch
    {
        ColumnDataType.Number => typeof(decimal),
        ColumnDataType.Boolean => typeof(bool),
        ColumnDataType.Date => typeof(DateOnly),
        ColumnDataType.DateTime => typeof(DateTime),
        ColumnDataType.Time => typeof(TimeSpan),
        _ => typeof(string),
    };

    private static bool TryParseBool(string text, out bool result)
    {
        if (bool.TryParse(text, out result)) return true;
        switch (text.Trim().ToLowerInvariant())
        {
            case "1": case "yes": case "y": case "on": result = true; return true;
            case "0": case "no": case "n": case "off": result = false; return true;
            default: return false;
        }
    }
}
