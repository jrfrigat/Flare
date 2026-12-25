using System.Globalization;
using System.Numerics;

namespace Flare.Components;

// Filter predicates behind FlareTypedColumn. Each predicate parses the filter once and compares native
// values per row; the text fallback mirrors DataGridPipeline.MatchesFilter so typed and untyped
// columns return the same rows for every operator, including nulls and unparseable filter text.
internal static class TypedColumnFilters
{
    public static Func<TItem, bool> CreateStringFilter<TItem>(DataGridFilter filter, Func<TItem, string?> selector)
    {
        var filterValue = filter.Value ?? "";
        switch (filter.Operator)
        {
            case FilterOperator.Contains:
                return item => (selector(item) ?? "").Contains(filterValue, StringComparison.OrdinalIgnoreCase);
            case FilterOperator.StartsWith:
                return item => (selector(item) ?? "").StartsWith(filterValue, StringComparison.OrdinalIgnoreCase);
            case FilterOperator.EndsWith:
                return item => (selector(item) ?? "").EndsWith(filterValue, StringComparison.OrdinalIgnoreCase);
            case FilterOperator.Equals:
                return item => string.Equals(selector(item) ?? "", filterValue, StringComparison.OrdinalIgnoreCase);
            case FilterOperator.NotEquals:
                return item => !string.Equals(selector(item) ?? "", filterValue, StringComparison.OrdinalIgnoreCase);
            case FilterOperator.GreaterThan:
            {
                var bound = new TextBound(filterValue);
                return item => CompareText(selector(item) ?? "", bound) > 0;
            }
            case FilterOperator.GreaterThanOrEqual:
            {
                var bound = new TextBound(filterValue);
                return item => CompareText(selector(item) ?? "", bound) >= 0;
            }
            case FilterOperator.LessThan:
            {
                var bound = new TextBound(filterValue);
                return item => CompareText(selector(item) ?? "", bound) < 0;
            }
            case FilterOperator.LessThanOrEqual:
            {
                var bound = new TextBound(filterValue);
                return item => CompareText(selector(item) ?? "", bound) <= 0;
            }
            case FilterOperator.Between:
            {
                var low = new TextBound(filterValue);
                var high = new TextBound(filter.Value2 ?? "");
                return item =>
                {
                    var text = selector(item) ?? "";
                    return CompareText(text, low) >= 0 && CompareText(text, high) <= 0;
                };
            }
            case FilterOperator.NotBetween:
            {
                var low = new TextBound(filterValue);
                var high = new TextBound(filter.Value2 ?? "");
                return item =>
                {
                    var text = selector(item) ?? "";
                    return !(CompareText(text, low) >= 0 && CompareText(text, high) <= 0);
                };
            }
            case FilterOperator.IsNull:
                return item => string.IsNullOrEmpty(selector(item));
            case FilterOperator.IsNotNull:
                return item => !string.IsNullOrEmpty(selector(item));
            case FilterOperator.In:
                return item => InValues(selector(item) ?? "", filter.Values);
            case FilterOperator.NotIn:
                return item => !InValues(selector(item) ?? "", filter.Values);
            default:
                return static _ => true;
        }
    }

    public static Func<TItem, bool> CreateNumber<TItem, TNumber>(DataGridFilter filter, Func<TItem, TNumber> selector)
        where TNumber : struct, INumber<TNumber>
    {
        var evaluate = BuildNumberEvaluator<TNumber>(filter);
        return item => evaluate(selector(item));
    }

    public static Func<TItem, bool> CreateNumber<TItem, TNumber>(DataGridFilter filter, Func<TItem, TNumber?> selector)
        where TNumber : struct, INumber<TNumber>
    {
        var evaluate = BuildNumberEvaluator<TNumber>(filter);
        var missing = MatchesText("", filter, filter.Value ?? "");
        return item => selector(item) is { } value ? evaluate(value) : missing;
    }

    private static Func<TNumber, bool> BuildNumberEvaluator<TNumber>(DataGridFilter filter)
        where TNumber : struct, INumber<TNumber>
    {
        var filterValue = filter.Value ?? "";
        var op = filter.Operator;
        switch (op)
        {
            case FilterOperator.IsNull: return static _ => false;
            case FilterOperator.IsNotNull: return static _ => true;
            case FilterOperator.Contains:
                return value => (value.ToString() ?? "").Contains(filterValue, StringComparison.OrdinalIgnoreCase);
            case FilterOperator.StartsWith:
                return value => (value.ToString() ?? "").StartsWith(filterValue, StringComparison.OrdinalIgnoreCase);
            case FilterOperator.EndsWith:
                return value => (value.ToString() ?? "").EndsWith(filterValue, StringComparison.OrdinalIgnoreCase);
            case FilterOperator.In:
                return value => InValues(value.ToString() ?? "", filter.Values);
            case FilterOperator.NotIn:
                return value => !InValues(value.ToString() ?? "", filter.Values);
        }

        var low = new NumberBound(filterValue);
        var high = new NumberBound(filter.Value2 ?? "");
        switch (op)
        {
            case FilterOperator.Equals:
                if (low.Parsed) return value => ToDouble(value).CompareTo(low.Value) == 0;
                return value => string.Equals(value.ToString() ?? "", low.Raw, StringComparison.OrdinalIgnoreCase);
            case FilterOperator.NotEquals:
                if (low.Parsed) return value => ToDouble(value).CompareTo(low.Value) != 0;
                return value => !string.Equals(value.ToString() ?? "", low.Raw, StringComparison.OrdinalIgnoreCase);
            case FilterOperator.GreaterThan:
                return value => CompareNumber(value, low) > 0;
            case FilterOperator.GreaterThanOrEqual:
                return value => CompareNumber(value, low) >= 0;
            case FilterOperator.LessThan:
                return value => CompareNumber(value, low) < 0;
            case FilterOperator.LessThanOrEqual:
                return value => CompareNumber(value, low) <= 0;
            case FilterOperator.Between:
                return value => CompareNumber(value, low) >= 0 && CompareNumber(value, high) <= 0;
            case FilterOperator.NotBetween:
                return value => !(CompareNumber(value, low) >= 0 && CompareNumber(value, high) <= 0);
            default:
                return static _ => true;
        }
    }

    public static Func<TItem, bool> CreateDateTimeFilter<TItem>(DataGridFilter filter, Func<TItem, DateTime> selector, bool dateOnly)
        => CreateTypedFilter(filter, selector, static v => v, static v => v.ToString(), ParseDateTime, dateOnly ? DateOf : null);

    public static Func<TItem, bool> CreateDateTimeFilter<TItem>(DataGridFilter filter, Func<TItem, DateTime?> selector, bool dateOnly)
    {
        var evaluate = CreateTypedEvaluator<DateTime, DateTime>(filter, static v => v, static v => v.ToString(), ParseDateTime, dateOnly ? DateOf : null);
        return NullableFilter(selector, evaluate, filter);
    }

    public static Func<TItem, bool> CreateDateOnlyFilter<TItem>(DataGridFilter filter, Func<TItem, DateOnly> selector, bool dateOnly)
        => CreateTypedFilter(filter, selector,
            static v => v.ToDateTime(TimeOnly.MinValue), static v => v.ToString(), ParseDateTime, dateOnly ? DateOf : null);

    public static Func<TItem, bool> CreateDateOnlyFilter<TItem>(DataGridFilter filter, Func<TItem, DateOnly?> selector, bool dateOnly)
    {
        var evaluate = CreateTypedEvaluator<DateOnly, DateTime>(filter,
            static v => v.ToDateTime(TimeOnly.MinValue), static v => v.ToString(), ParseDateTime, dateOnly ? DateOf : null);
        return NullableFilter(selector, evaluate, filter);
    }

    public static Func<TItem, bool> CreateDateTimeOffsetFilter<TItem>(DataGridFilter filter, Func<TItem, DateTimeOffset> selector, bool dateOnly)
        => CreateTypedFilter(filter, selector, static v => v.DateTime, static v => v.ToString(), ParseDateTime, dateOnly ? DateOf : null);

    public static Func<TItem, bool> CreateDateTimeOffsetFilter<TItem>(DataGridFilter filter, Func<TItem, DateTimeOffset?> selector, bool dateOnly)
    {
        var evaluate = CreateTypedEvaluator<DateTimeOffset, DateTime>(filter,
            static v => v.DateTime, static v => v.ToString(), ParseDateTime, dateOnly ? DateOf : null);
        return NullableFilter(selector, evaluate, filter);
    }

    public static Func<TItem, bool> CreateTimeOnlyFilter<TItem>(DataGridFilter filter, Func<TItem, TimeOnly> selector)
        => CreateTypedFilter(filter, selector, static v => v.ToTimeSpan(), static v => v.ToString(), ParseTime, null);

    public static Func<TItem, bool> CreateTimeOnlyFilter<TItem>(DataGridFilter filter, Func<TItem, TimeOnly?> selector)
    {
        var evaluate = CreateTypedEvaluator<TimeOnly, TimeSpan>(filter,
            static v => v.ToTimeSpan(), static v => v.ToString(), ParseTime, null);
        return NullableFilter(selector, evaluate, filter);
    }

    public static Func<TItem, bool> CreateTimeSpanFilter<TItem>(DataGridFilter filter, Func<TItem, TimeSpan> selector)
        => CreateTypedFilter(filter, selector, static v => v, static v => v.ToString(), ParseTime, null);

    public static Func<TItem, bool> CreateTimeSpanFilter<TItem>(DataGridFilter filter, Func<TItem, TimeSpan?> selector)
    {
        var evaluate = CreateTypedEvaluator<TimeSpan, TimeSpan>(filter,
            static v => v, static v => v.ToString(), ParseTime, null);
        return NullableFilter(selector, evaluate, filter);
    }

    public static Func<TItem, bool> CreateDateTimeAsTimeFilter<TItem>(DataGridFilter filter, Func<TItem, DateTime> selector)
        => CreateTypedFilter(filter, selector, static v => v.TimeOfDay, static v => v.ToString(), ParseTime, null);

    public static Func<TItem, bool> CreateDateTimeAsTimeFilter<TItem>(DataGridFilter filter, Func<TItem, DateTime?> selector)
    {
        var evaluate = CreateTypedEvaluator<DateTime, TimeSpan>(filter,
            static v => v.TimeOfDay, static v => v.ToString(), ParseTime, null);
        return NullableFilter(selector, evaluate, filter);
    }

    public static Func<TItem, bool> CreateBooleanFilter<TItem>(DataGridFilter filter, Func<TItem, bool> selector)
        => CreateTypedFilter(filter, selector, static v => v, static v => v.ToString(), ParseBool, null);

    public static Func<TItem, bool> CreateBooleanFilter<TItem>(DataGridFilter filter, Func<TItem, bool?> selector)
    {
        var evaluate = CreateTypedEvaluator<bool, bool>(filter, static v => v, static v => v.ToString(), ParseBool, null);
        return NullableFilter(selector, evaluate, filter);
    }

    private static DateTime DateOf(DateTime value) => value.Date;

    private static Func<TItem, bool> NullableFilter<TItem, TValue>(Func<TItem, TValue?> selector,
        Func<TValue, bool> evaluate, DataGridFilter filter) where TValue : struct
    {
        var missing = MatchesText("", filter, filter.Value ?? "");
        return item => selector(item) is { } value ? evaluate(value) : missing;
    }

    private static Func<TItem, bool> CreateTypedFilter<TItem, TValue, TKey>(DataGridFilter filter,
        Func<TItem, TValue> selector, Func<TValue, TKey> keyOf, Func<TValue, string> textOf,
        Func<string, (bool Parsed, TKey Value)> parse, Func<TKey, TKey>? normalize)
    {
        var evaluate = CreateTypedEvaluator(filter, keyOf, textOf, parse, normalize);
        return item => evaluate(selector(item));
    }

    private static Func<TValue, bool> CreateTypedEvaluator<TValue, TKey>(DataGridFilter filter,
        Func<TValue, TKey> keyOf, Func<TValue, string> textOf,
        Func<string, (bool Parsed, TKey Value)> parse, Func<TKey, TKey>? normalize)
    {
        var filterValue = filter.Value ?? "";
        var op = filter.Operator;
        if (op is FilterOperator.Contains or FilterOperator.StartsWith or FilterOperator.EndsWith
            or FilterOperator.In or FilterOperator.NotIn)
            return value => MatchesText(textOf(value), filter, filterValue);
        if (op == FilterOperator.IsNull) return static _ => false;
        if (op == FilterOperator.IsNotNull) return static _ => true;

        var low = MakeOperand(filterValue, parse, normalize);
        var high = MakeOperand(filter.Value2 ?? "", parse, normalize);
        var comparer = Comparer<TKey>.Default;
        Func<TValue, TKey> key = normalize is null ? keyOf : value => normalize(keyOf(value));
        switch (op)
        {
            case FilterOperator.Equals:
                if (low.Parsed) return value => comparer.Compare(key(value), low.Value) == 0;
                return value => string.Equals(textOf(value), low.Raw, StringComparison.OrdinalIgnoreCase);
            case FilterOperator.NotEquals:
                if (low.Parsed) return value => comparer.Compare(key(value), low.Value) != 0;
                return value => !string.Equals(textOf(value), low.Raw, StringComparison.OrdinalIgnoreCase);
            case FilterOperator.GreaterThan:
                return value => CompareKey(value, low, key, textOf, comparer) > 0;
            case FilterOperator.GreaterThanOrEqual:
                return value => CompareKey(value, low, key, textOf, comparer) >= 0;
            case FilterOperator.LessThan:
                return value => CompareKey(value, low, key, textOf, comparer) < 0;
            case FilterOperator.LessThanOrEqual:
                return value => CompareKey(value, low, key, textOf, comparer) <= 0;
            case FilterOperator.Between:
                return value => CompareKey(value, low, key, textOf, comparer) >= 0
                    && CompareKey(value, high, key, textOf, comparer) <= 0;
            case FilterOperator.NotBetween:
                return value => !(CompareKey(value, low, key, textOf, comparer) >= 0
                    && CompareKey(value, high, key, textOf, comparer) <= 0);
            default:
                return static _ => true;
        }
    }

    private static KeyOperand<TKey> MakeOperand<TKey>(string raw,
        Func<string, (bool Parsed, TKey Value)> parse, Func<TKey, TKey>? normalize)
    {
        if (raw.Length == 0) return new KeyOperand<TKey>(false, raw, default!);
        var (parsed, value) = parse(raw);
        if (!parsed) return new KeyOperand<TKey>(false, raw, default!);
        return new KeyOperand<TKey>(true, raw, normalize is null ? value : normalize(value));
    }

    private static int CompareKey<TValue, TKey>(TValue value, in KeyOperand<TKey> operand,
        Func<TValue, TKey> keyOf, Func<TValue, string> textOf, IComparer<TKey> comparer)
        => operand.Parsed
            ? comparer.Compare(keyOf(value), operand.Value)
            : CompareValues(textOf(value), operand.Raw);

    private static bool MatchesText(string itemValue, DataGridFilter filter, string filterValue)
    {
        var filterValue2 = filter.Value2 ?? "";
        return filter.Operator switch
        {
            FilterOperator.Contains => itemValue.Contains(filterValue, StringComparison.OrdinalIgnoreCase),
            FilterOperator.StartsWith => itemValue.StartsWith(filterValue, StringComparison.OrdinalIgnoreCase),
            FilterOperator.EndsWith => itemValue.EndsWith(filterValue, StringComparison.OrdinalIgnoreCase),
            FilterOperator.Equals => string.Equals(itemValue, filterValue, StringComparison.OrdinalIgnoreCase),
            FilterOperator.NotEquals => !string.Equals(itemValue, filterValue, StringComparison.OrdinalIgnoreCase),
            FilterOperator.GreaterThan => CompareValues(itemValue, filterValue) > 0,
            FilterOperator.GreaterThanOrEqual => CompareValues(itemValue, filterValue) >= 0,
            FilterOperator.LessThan => CompareValues(itemValue, filterValue) < 0,
            FilterOperator.LessThanOrEqual => CompareValues(itemValue, filterValue) <= 0,
            FilterOperator.Between => CompareValues(itemValue, filterValue) >= 0 && CompareValues(itemValue, filterValue2) <= 0,
            FilterOperator.NotBetween => !(CompareValues(itemValue, filterValue) >= 0 && CompareValues(itemValue, filterValue2) <= 0),
            FilterOperator.IsNull => itemValue.Length == 0,
            FilterOperator.IsNotNull => itemValue.Length > 0,
            FilterOperator.In => InValues(itemValue, filter.Values),
            FilterOperator.NotIn => !InValues(itemValue, filter.Values),
            _ => true,
        };
    }

    private static bool InValues(string itemValue, IReadOnlyList<string>? values)
    {
        if (values is null) return false;
        for (var i = 0; i < values.Count; i++)
            if (string.Equals(itemValue, values[i], StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    private static int CompareText(string text, TextBound bound)
    {
        if (bound.HasNumber && double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var number))
            return number.CompareTo(bound.Number);
        return string.Compare(text, bound.Raw, StringComparison.OrdinalIgnoreCase);
    }

    private static double ToDouble<TNumber>(TNumber value) where TNumber : struct, INumber<TNumber>
        => double.CreateChecked(value);

    private static int CompareNumber<TNumber>(TNumber value, in NumberBound bound) where TNumber : struct, INumber<TNumber>
        => bound.Parsed ? ToDouble(value).CompareTo(bound.Value) : CompareValues(value.ToString() ?? "", bound.Raw);

    private static int CompareValues(string a, string b)
    {
        if (double.TryParse(a, NumberStyles.Any, CultureInfo.InvariantCulture, out var da)
            && double.TryParse(b, NumberStyles.Any, CultureInfo.InvariantCulture, out var db))
            return da.CompareTo(db);
        return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
    }

    private static (bool Parsed, DateTime Value) ParseDateTime(string raw)
        => TryParseDateTime(raw, out var value) ? (true, value) : (false, default);

    private static (bool Parsed, TimeSpan Value) ParseTime(string raw)
        => TryParseTime(raw, out var value) ? (true, value) : (false, default);

    private static (bool Parsed, bool Value) ParseBool(string raw)
        => TryParseBool(raw, out var value) ? (true, value) : (false, false);

    private static bool TryParseDouble(string s, out double result)
        => double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out result)
        || double.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out result);

    private static bool TryParseDateTime(string s, out DateTime result)
        => DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out result)
        || DateTime.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.None, out result);

    private static bool TryParseTime(string s, out TimeSpan result)
    {
        if (TimeOnly.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var to)) { result = to.ToTimeSpan(); return true; }
        if (TimeOnly.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.None, out to)) { result = to.ToTimeSpan(); return true; }
        return TimeSpan.TryParse(s, CultureInfo.InvariantCulture, out result);
    }

    private static bool TryParseBool(string s, out bool result)
    {
        if (bool.TryParse(s, out result)) return true;
        switch (s.Trim().ToLowerInvariant())
        {
            case "1": case "yes": case "y": case "on": result = true; return true;
            case "0": case "no": case "n": case "off": result = false; return true;
            default: return false;
        }
    }

    private readonly struct TextBound
    {
        public readonly string Raw;
        public readonly bool HasNumber;
        public readonly double Number;

        public TextBound(string raw)
        {
            Raw = raw;
            HasNumber = double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var number);
            Number = number;
        }
    }

    private readonly struct NumberBound
    {
        public readonly string Raw;
        public readonly bool Parsed;
        public readonly double Value;

        public NumberBound(string raw)
        {
            Raw = raw;
            var value = 0d;
            Parsed = raw.Length > 0 && TryParseDouble(raw, out value);
            Value = Parsed ? value : 0d;
        }
    }

    private readonly struct KeyOperand<TKey>
    {
        public readonly bool Parsed;
        public readonly string Raw;
        public readonly TKey Value;

        public KeyOperand(bool parsed, string raw, TKey value)
        {
            Parsed = parsed;
            Raw = raw;
            Value = value;
        }
    }
}
