using System.Globalization;

namespace Flare.Components.Tests;

/// <summary>
/// A typed column value accessor must return exactly the rows the boxed selector path returns for
/// every filter operator and type, while comparing native values without boxing or formatting every
/// row. Parity is asserted against the untyped pipeline, and hot paths are measured with
/// GC.GetAllocatedBytesForCurrentThread.
/// </summary>
public sealed partial class DataGridTypedValueTests
{
    private sealed record TextRow(int Id, string? Name);

    private sealed record NumberRow(
        int Id, int Score, decimal Amount, double Ratio, float Level, long Big, int? Optional);

    private sealed record DateRow(
        int Id, DateTime When, DateOnly Day, TimeOnly Time, TimeSpan Span, DateTimeOffset Offset,
        DateTime? OptionalWhen, bool Active, bool? OptionalFlag);

    private enum Priority { Low, High }

    private sealed record EnumRow(int Id, Priority Priority);

    private static readonly TextRow[] TextRows =
    [
        new(1, null), new(2, ""), new(3, "Alpha"), new(4, "alpha"), new(5, "Beta"), new(6, "10"),
        new(7, "9"), new(8, "100"), new(9, "2"), new(10, "2.5"), new(11, "a b"), new(12, "BETA"),
    ];

    private static readonly NumberRow[] NumberRows =
    [
        new(1, 85, 85.0m, 0.1, 0.1f, 9007199254740993L, 85),
        new(2, 9, 85.50m, 0.2, 0.2f, 42L, null),
        new(3, 100, -3.25m, 1.5, 1.5f, -7L, 9),
        new(4, 0, 0m, double.NaN, 0f, 0L, 0),
        new(5, -5, 12345678901234567890.123m, 2.0, -2.5f, long.MaxValue, -5),
        new(6, 85, 10m, 85.0, 85f, 10L, null),
    ];

    private static readonly DateRow[] DateRows =
    [
        new(1, new DateTime(2026, 1, 1), new DateOnly(2026, 1, 1), new TimeOnly(9, 30),
            TimeSpan.FromMinutes(90), new DateTimeOffset(2026, 1, 1, 9, 30, 0, TimeSpan.FromHours(2)),
            new DateTime(2026, 1, 1), true, true),
        new(2, new DateTime(2026, 6, 1, 13, 30, 0), new DateOnly(2026, 6, 1), new TimeOnly(13, 30),
            TimeSpan.FromHours(3), new DateTimeOffset(2026, 6, 1, 13, 30, 0, TimeSpan.FromHours(-5)),
            null, false, null),
        new(3, new DateTime(2025, 12, 31, 23, 59, 59), new DateOnly(2025, 12, 31), new TimeOnly(23, 59),
            TimeSpan.FromMinutes(5), new DateTimeOffset(2025, 12, 31, 23, 59, 0, TimeSpan.Zero),
            new DateTime(2025, 12, 31, 23, 59, 0), true, false),
        new(4, new DateTime(2026, 3, 15), new DateOnly(2026, 3, 15), TimeOnly.MinValue, TimeSpan.Zero,
            new DateTimeOffset(2026, 3, 15, 0, 0, 0, TimeSpan.FromHours(1)),
            new DateTime(2026, 3, 15), false, true),
    ];

    private static void AssertFilterParity<TItem, TValue>(IReadOnlyList<TItem> rows, string key,
        ColumnDataType type, Func<TItem, TValue> typed, params DataGridFilter[] filters)
    {
        var boxed = (Func<TItem, object?>)(item => typed(item));
        var types = type is ColumnDataType.Text or ColumnDataType.Auto
            ? null
            : new Dictionary<string, ColumnDataType> { [key] = type };
        var untyped = new DataGridColumnStrategies<TItem>
        {
            FilterSelectors = new Dictionary<string, Func<TItem, object?>> { [key] = boxed },
            ColumnTypes = types,
        };
        var accessor = DataGridColumnValue.For(typed);
        var typedStrategies = new DataGridColumnStrategies<TItem>
        {
            FilterSelectors = new Dictionary<string, Func<TItem, object?>> { [key] = boxed },
            ColumnTypes = types,
            ColumnValues = new Dictionary<string, IDataGridColumnValue<TItem>> { [key] = accessor },
        };

        foreach (var filter in filters)
        {
            Assert.NotNull(accessor.CreateFilterPredicate(filter, type));
            var expected = DataGridPipeline<TItem>.Execute(rows, [], [filter], null, null, null, null, 0, int.MaxValue, untyped).Items;
            var actual = DataGridPipeline<TItem>.Execute(rows, [], [filter], null, null, null, null, 0, int.MaxValue, typedStrategies).Items;
            Assert.Equal(expected, actual);
        }
    }

    private static void AssertSortParity<TItem, TValue>(IReadOnlyList<TItem> rows, string key,
        Func<TItem, TValue> typed, params DataGridSort[] sorts)
    {
        var boxed = (Func<TItem, object?>)(item => typed(item));
        var accessor = DataGridColumnValue.For(typed);
        var untyped = new DataGridColumnStrategies<TItem>
        {
            SortSelectors = new Dictionary<string, Func<TItem, object?>> { [key] = boxed },
        };
        var typedStrategies = new DataGridColumnStrategies<TItem>
        {
            SortSelectors = new Dictionary<string, Func<TItem, object?>> { [key] = boxed },
            ColumnValues = new Dictionary<string, IDataGridColumnValue<TItem>> { [key] = accessor },
        };

        var expected = DataGridPipeline<TItem>.Execute(rows, sorts, [], null, null, null, null, 0, int.MaxValue, untyped).Items;
        var actual = DataGridPipeline<TItem>.Execute(rows, sorts, [], null, null, null, null, 0, int.MaxValue, typedStrategies).Items;
        Assert.Equal(expected, actual);

        var untypedComparison = DataGridPipeline<TItem>.BuildComparison(sorts, untyped);
        var typedComparison = DataGridPipeline<TItem>.BuildComparison(sorts, typedStrategies);
        Assert.NotNull(untypedComparison);
        Assert.NotNull(typedComparison);
        var expectedOrder = rows.OrderBy(x => x, Comparer<TItem>.Create(untypedComparison!)).ToList();
        var actualOrder = rows.OrderBy(x => x, Comparer<TItem>.Create(typedComparison!)).ToList();
        Assert.Equal(expectedOrder, actualOrder);
    }

    [Fact]
    public void StringFilter_MatchesTheUntypedPathForEveryOperator()
    {
        AssertFilterParity(TextRows, "Name", ColumnDataType.Text, r => r.Name,
            new DataGridFilter("Name", FilterOperator.Contains, "a"),
            new DataGridFilter("Name", FilterOperator.Contains, "10"),
            new DataGridFilter("Name", FilterOperator.Contains, ""),
            new DataGridFilter("Name", FilterOperator.StartsWith, "A"),
            new DataGridFilter("Name", FilterOperator.EndsWith, "0"),
            new DataGridFilter("Name", FilterOperator.Equals, "alpha"),
            new DataGridFilter("Name", FilterOperator.Equals, ""),
            new DataGridFilter("Name", FilterOperator.NotEquals, "alpha"),
            new DataGridFilter("Name", FilterOperator.NotEquals, ""),
            new DataGridFilter("Name", FilterOperator.GreaterThan, "5"),
            new DataGridFilter("Name", FilterOperator.GreaterThanOrEqual, "10"),
            new DataGridFilter("Name", FilterOperator.LessThan, "10"),
            new DataGridFilter("Name", FilterOperator.LessThanOrEqual, "9"),
            new DataGridFilter("Name", FilterOperator.Between, "2", "100"),
            new DataGridFilter("Name", FilterOperator.NotBetween, "2", "100"),
            new DataGridFilter("Name", FilterOperator.IsNull),
            new DataGridFilter("Name", FilterOperator.IsNotNull),
            new DataGridFilter("Name", FilterOperator.In, Values: ["a b", "beta", ""]),
            new DataGridFilter("Name", FilterOperator.NotIn, Values: ["a b"]),
            new DataGridFilter("Name", FilterOperator.In),
            new DataGridFilter("Name", FilterOperator.NotIn));
    }

    [Fact]
    public void IntegerFilter_MatchesTheUntypedPathForEveryOperator()
    {
        AssertFilterParity(NumberRows, "Score", ColumnDataType.Number, r => r.Score,
            new DataGridFilter("Score", FilterOperator.Equals, "85"),
            new DataGridFilter("Score", FilterOperator.Equals, "85.0"),
            new DataGridFilter("Score", FilterOperator.Equals, "85.5"),
            new DataGridFilter("Score", FilterOperator.Equals, "abc"),
            new DataGridFilter("Score", FilterOperator.Equals, ""),
            new DataGridFilter("Score", FilterOperator.NotEquals, "85"),
            new DataGridFilter("Score", FilterOperator.GreaterThan, "85"),
            new DataGridFilter("Score", FilterOperator.GreaterThan, "85.5"),
            new DataGridFilter("Score", FilterOperator.GreaterThan, "abc"),
            new DataGridFilter("Score", FilterOperator.GreaterThanOrEqual, "85"),
            new DataGridFilter("Score", FilterOperator.LessThan, "85"),
            new DataGridFilter("Score", FilterOperator.LessThanOrEqual, "-5"),
            new DataGridFilter("Score", FilterOperator.Between, "10", "90"),
            new DataGridFilter("Score", FilterOperator.Between, "10", "abc"),
            new DataGridFilter("Score", FilterOperator.NotBetween, "10", "90"),
            new DataGridFilter("Score", FilterOperator.IsNull),
            new DataGridFilter("Score", FilterOperator.IsNotNull),
            new DataGridFilter("Score", FilterOperator.Contains, "8"),
            new DataGridFilter("Score", FilterOperator.StartsWith, "8"),
            new DataGridFilter("Score", FilterOperator.EndsWith, "5"),
            new DataGridFilter("Score", FilterOperator.In, Values: ["9", "100"]),
            new DataGridFilter("Score", FilterOperator.NotIn, Values: ["9", "100"]),
            new DataGridFilter("Score", FilterOperator.In));
    }

    [Fact]
    public void NumericTypes_ComparisonsMatchTheBoxedDoublePath()
    {
        AssertFilterParity(NumberRows, "Amount", ColumnDataType.Number, r => r.Amount,
            new DataGridFilter("Amount", FilterOperator.Equals, "85.0"),
            new DataGridFilter("Amount", FilterOperator.Equals, "85.50"),
            new DataGridFilter("Amount", FilterOperator.GreaterThan, "85.25"),
            new DataGridFilter("Amount", FilterOperator.LessThanOrEqual, "-3.25"),
            new DataGridFilter("Amount", FilterOperator.Between, "0", "85.5"),
            new DataGridFilter("Amount", FilterOperator.NotBetween, "0", "85.5"));

        AssertFilterParity(NumberRows, "Ratio", ColumnDataType.Number, r => r.Ratio,
            new DataGridFilter("Ratio", FilterOperator.Equals, "0.1"),
            new DataGridFilter("Ratio", FilterOperator.Equals, "NaN"),
            new DataGridFilter("Ratio", FilterOperator.GreaterThan, "1"),
            new DataGridFilter("Ratio", FilterOperator.LessThan, "NaN"),
            new DataGridFilter("Ratio", FilterOperator.Between, "0.15", "2"));

        AssertFilterParity(NumberRows, "Level", ColumnDataType.Number, r => r.Level,
            new DataGridFilter("Level", FilterOperator.Equals, "0.1"),
            new DataGridFilter("Level", FilterOperator.GreaterThan, "0.15"),
            new DataGridFilter("Level", FilterOperator.LessThanOrEqual, "-2.5"),
            new DataGridFilter("Level", FilterOperator.Between, "0", "1.5"));

        AssertFilterParity(NumberRows, "Big", ColumnDataType.Number, r => r.Big,
            new DataGridFilter("Big", FilterOperator.Equals, "9007199254740992"),
            new DataGridFilter("Big", FilterOperator.GreaterThan, "42"),
            new DataGridFilter("Big", FilterOperator.LessThan, "0"));

        AssertFilterParity(NumberRows, "Optional", ColumnDataType.Number, r => r.Optional,
            new DataGridFilter("Optional", FilterOperator.Equals, "85"),
            new DataGridFilter("Optional", FilterOperator.NotEquals, "85"),
            new DataGridFilter("Optional", FilterOperator.GreaterThan, "0"),
            new DataGridFilter("Optional", FilterOperator.LessThan, "0"),
            new DataGridFilter("Optional", FilterOperator.Between, "0", "90"),
            new DataGridFilter("Optional", FilterOperator.IsNull),
            new DataGridFilter("Optional", FilterOperator.IsNotNull),
            new DataGridFilter("Optional", FilterOperator.Contains, "8"),
            new DataGridFilter("Optional", FilterOperator.Equals, "0"));
    }

    [Fact]
    public void DateAndTimeFilters_MatchTheUntypedPath()
    {
        AssertFilterParity(DateRows, "When", ColumnDataType.DateTime, r => r.When,
            new DataGridFilter("When", FilterOperator.Equals, "2026-06-01T13:30:00"),
            new DataGridFilter("When", FilterOperator.Equals, "2026-06-01 13:30:00"),
            new DataGridFilter("When", FilterOperator.Equals, "not a date"),
            new DataGridFilter("When", FilterOperator.NotEquals, "2026-01-01T00:00:00"),
            new DataGridFilter("When", FilterOperator.GreaterThan, "2026-05-01"),
            new DataGridFilter("When", FilterOperator.GreaterThan, "not a date"),
            new DataGridFilter("When", FilterOperator.GreaterThanOrEqual, "2026-01-01T00:00:00"),
            new DataGridFilter("When", FilterOperator.LessThan, "2026-01-01T00:00:00"),
            new DataGridFilter("When", FilterOperator.LessThanOrEqual, "2025-12-31T23:59:59"),
            new DataGridFilter("When", FilterOperator.Between, "2026-01-01", "2026-07-01"),
            new DataGridFilter("When", FilterOperator.NotBetween, "2026-01-01", "2026-07-01"),
            new DataGridFilter("When", FilterOperator.IsNull),
            new DataGridFilter("When", FilterOperator.Contains, "2026"),
            new DataGridFilter("When", FilterOperator.In, Values: ["2026-06-01 13:30:00"]));

        AssertFilterParity(DateRows, "Day", ColumnDataType.Date, r => r.Day,
            new DataGridFilter("Day", FilterOperator.Equals, "2026-01-01"),
            new DataGridFilter("Day", FilterOperator.GreaterThan, "2026-05-01"),
            new DataGridFilter("Day", FilterOperator.LessThanOrEqual, "2025-12-31"),
            new DataGridFilter("Day", FilterOperator.Between, "2026-01-01", "2026-04-01"),
            new DataGridFilter("Day", FilterOperator.Equals, "2026-01-01T12:00:00"));

        AssertFilterParity(DateRows, "Day", ColumnDataType.DateTime, r => r.Day,
            new DataGridFilter("Day", FilterOperator.Equals, "2026-01-01T00:00:00"),
            new DataGridFilter("Day", FilterOperator.GreaterThan, "2025-12-31T12:00:00"),
            new DataGridFilter("Day", FilterOperator.LessThan, "2026-01-01T12:00:00"));

        AssertFilterParity(DateRows, "Time", ColumnDataType.Time, r => r.Time,
            new DataGridFilter("Time", FilterOperator.Equals, "13:30"),
            new DataGridFilter("Time", FilterOperator.GreaterThan, "10:00"),
            new DataGridFilter("Time", FilterOperator.LessThanOrEqual, "13:30"),
            new DataGridFilter("Time", FilterOperator.Between, "09:30", "13:30"));

        AssertFilterParity(DateRows, "Span", ColumnDataType.Time, r => r.Span,
            new DataGridFilter("Span", FilterOperator.GreaterThan, "01:30"),
            new DataGridFilter("Span", FilterOperator.Equals, "01:30:00"),
            new DataGridFilter("Span", FilterOperator.Between, "00:00", "02:00"));

        AssertFilterParity(DateRows, "When", ColumnDataType.Time, r => r.When,
            new DataGridFilter("When", FilterOperator.GreaterThan, "10:00"),
            new DataGridFilter("When", FilterOperator.LessThanOrEqual, "13:30"),
            new DataGridFilter("When", FilterOperator.Between, "09:00", "13:00"));

        AssertFilterParity(DateRows, "Offset", ColumnDataType.DateTime, r => r.Offset,
            new DataGridFilter("Offset", FilterOperator.Equals, "2026-06-01T13:30:00"),
            new DataGridFilter("Offset", FilterOperator.GreaterThan, "2026-05-01"),
            new DataGridFilter("Offset", FilterOperator.Between, "2026-01-01", "2026-07-01"));

        AssertFilterParity(DateRows, "Offset", ColumnDataType.Date, r => r.Offset,
            new DataGridFilter("Offset", FilterOperator.Equals, "2026-06-01"),
            new DataGridFilter("Offset", FilterOperator.LessThan, "2026-01-01"));

        AssertFilterParity(DateRows, "OptionalWhen", ColumnDataType.DateTime, r => r.OptionalWhen,
            new DataGridFilter("OptionalWhen", FilterOperator.IsNull),
            new DataGridFilter("OptionalWhen", FilterOperator.IsNotNull),
            new DataGridFilter("OptionalWhen", FilterOperator.GreaterThan, "2026-01-01"),
            new DataGridFilter("OptionalWhen", FilterOperator.Equals, "2026-01-01T00:00:00"));
    }

    [Fact]
    public void BooleanFilters_MatchTheUntypedPath()
    {
        AssertFilterParity(DateRows, "Active", ColumnDataType.Boolean, r => r.Active,
            new DataGridFilter("Active", FilterOperator.Equals, "true"),
            new DataGridFilter("Active", FilterOperator.Equals, "True"),
            new DataGridFilter("Active", FilterOperator.Equals, "1"),
            new DataGridFilter("Active", FilterOperator.Equals, "yes"),
            new DataGridFilter("Active", FilterOperator.Equals, "0"),
            new DataGridFilter("Active", FilterOperator.Equals, "off"),
            new DataGridFilter("Active", FilterOperator.Equals, "maybe"),
            new DataGridFilter("Active", FilterOperator.NotEquals, "false"),
            new DataGridFilter("Active", FilterOperator.GreaterThan, "false"),
            new DataGridFilter("Active", FilterOperator.LessThanOrEqual, "true"),
            new DataGridFilter("Active", FilterOperator.Contains, "Tru"),
            new DataGridFilter("Active", FilterOperator.IsNull),
            new DataGridFilter("Active", FilterOperator.IsNotNull),
            new DataGridFilter("Active", FilterOperator.In, Values: ["true"]),
            new DataGridFilter("Active", FilterOperator.NotIn, Values: ["1", "yes"]));

        AssertFilterParity(DateRows, "OptionalFlag", ColumnDataType.Boolean, r => r.OptionalFlag,
            new DataGridFilter("OptionalFlag", FilterOperator.Equals, "true"),
            new DataGridFilter("OptionalFlag", FilterOperator.NotEquals, "true"),
            new DataGridFilter("OptionalFlag", FilterOperator.GreaterThan, "false"),
            new DataGridFilter("OptionalFlag", FilterOperator.IsNull),
            new DataGridFilter("OptionalFlag", FilterOperator.IsNotNull));
    }

    [Fact]
    public void UnsupportedColumnType_FallsBackToTheUntypedPath()
    {
        var rows = new[] { new EnumRow(1, Priority.Low), new EnumRow(2, Priority.High) };
        var boxed = (Func<EnumRow, object?>)(r => r.Priority);
        var accessor = DataGridColumnValue.For((EnumRow r) => r.Priority);
        var filter = new DataGridFilter("Priority", FilterOperator.Equals, "High");
        Assert.Null(accessor.CreateFilterPredicate(filter, ColumnDataType.Enum));

        var untyped = new DataGridColumnStrategies<EnumRow>
        {
            FilterSelectors = new Dictionary<string, Func<EnumRow, object?>> { ["Priority"] = boxed },
            ColumnTypes = new Dictionary<string, ColumnDataType> { ["Priority"] = ColumnDataType.Enum },
        };
        var typed = new DataGridColumnStrategies<EnumRow>
        {
            FilterSelectors = untyped.FilterSelectors,
            ColumnTypes = untyped.ColumnTypes,
            ColumnValues = new Dictionary<string, IDataGridColumnValue<EnumRow>> { ["Priority"] = accessor },
        };
        var expected = DataGridPipeline<EnumRow>.Execute(rows, [], [filter], null, null, null, null, 0, int.MaxValue, untyped).Items;
        var actual = DataGridPipeline<EnumRow>.Execute(rows, [], [filter], null, null, null, null, 0, int.MaxValue, typed).Items;
        Assert.Equal(expected, actual);
    }
}
