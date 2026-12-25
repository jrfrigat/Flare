using System.Globalization;

namespace Flare.Components.Tests;

/// <summary>
/// A typed column value accessor must return exactly the rows the boxed selector path returns for
/// every filter operator and type, while comparing native values without boxing or formatting every
/// row. Parity is asserted against the untyped pipeline, and hot paths are measured with
/// GC.GetAllocatedBytesForCurrentThread.
/// </summary>
public sealed class DataGridTypedValueTests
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

    [Fact]
    public void Sorting_MatchesTheUntypedPathIncludingNullsAndMultiSort()
    {
        AssertSortParity(TextRows, "Name", r => r.Name,
            new DataGridSort("Name", SortDirection.Ascending));
        AssertSortParity(TextRows, "Name", r => r.Name,
            new DataGridSort("Name", SortDirection.Descending));
        AssertSortParity(NumberRows, "Score", r => r.Score,
            new DataGridSort("Score", SortDirection.Ascending));
        AssertSortParity(NumberRows, "Score", r => r.Score,
            new DataGridSort("Score", SortDirection.Descending));
        AssertSortParity(NumberRows, "Optional", r => r.Optional,
            new DataGridSort("Optional", SortDirection.Ascending));
        AssertSortParity(NumberRows, "Amount", r => r.Amount,
            new DataGridSort("Amount", SortDirection.Descending));
        AssertSortParity(NumberRows, "Ratio", r => r.Ratio,
            new DataGridSort("Ratio", SortDirection.Ascending));
        AssertSortParity(DateRows, "When", r => r.When,
            new DataGridSort("When", SortDirection.Ascending));
        AssertSortParity(DateRows, "Day", r => r.Day,
            new DataGridSort("Day", SortDirection.Descending));
        AssertSortParity(DateRows, "Offset", r => r.Offset,
            new DataGridSort("Offset", SortDirection.Ascending));
        AssertSortParity(DateRows, "OptionalFlag", r => r.OptionalFlag,
            new DataGridSort("OptionalFlag", SortDirection.Ascending));
    }

    [Fact]
    public void MultiColumnTypedSort_OrdersByEachKeyInTurn()
    {
        var accessors = new Dictionary<string, IDataGridColumnValue<NumberRow>>
        {
            ["Score"] = DataGridColumnValue.For((NumberRow r) => r.Score),
            ["Amount"] = DataGridColumnValue.For((NumberRow r) => r.Amount),
        };
        var strategies = new DataGridColumnStrategies<NumberRow> { ColumnValues = accessors };
        var sorts = new[]
        {
            new DataGridSort("Score", SortDirection.Ascending),
            new DataGridSort("Amount", SortDirection.Descending),
        };
        var ordered = DataGridPipeline<NumberRow>.Execute(NumberRows, sorts, [], null, null, null, null, 0, int.MaxValue, strategies)
            .Items.Select(r => r.Id).ToArray();

        // Score ascending: -5 (5), 0 (4), 9 (2), 85 (1,6), 100 (3). Within 85, Amount descending puts 85.0 (1) before 10 (6).
        Assert.Equal([5, 4, 2, 1, 6, 3], ordered);
    }

    [Fact]
    public void CustomComparerAndFilter_WinOverTypedValue()
    {
        var accessor = DataGridColumnValue.For((NumberRow r) => r.Score);
        var strategies = new DataGridColumnStrategies<NumberRow>
        {
            ColumnValues = new Dictionary<string, IDataGridColumnValue<NumberRow>> { ["Score"] = accessor },
            SortComparers = new Dictionary<string, Comparison<NumberRow>>
            {
                ["Score"] = (a, b) => b.Score.CompareTo(a.Score),
            },
            ColumnFilters = new Dictionary<string, Func<NumberRow, string, bool>>
            {
                ["Score"] = (row, text) => row.Score == int.Parse(text, CultureInfo.InvariantCulture),
            },
        };
        var ordered = DataGridPipeline<NumberRow>.Execute(NumberRows, [new DataGridSort("Score", SortDirection.Ascending)],
            [], null, null, null, null, 0, int.MaxValue, strategies).Items.Select(r => r.Score).ToArray();
        Assert.Equal(ordered.OrderByDescending(x => x).ToArray(), ordered);

        var filtered = DataGridPipeline<NumberRow>.Execute(NumberRows, [], [new DataGridFilter("Score", FilterOperator.Equals, "85")],
            null, null, null, null, 0, int.MaxValue, strategies).Items;
        Assert.Equal([85, 85], filtered.Select(r => r.Score).ToArray());
    }

    [Fact]
    public void StringContainsText_MatchesAndDoesNotAllocate()
    {
        var accessor = DataGridColumnValue.For((TextRow r) => r.Name);
        Assert.True(accessor.ContainsText(new TextRow(1, "Alpha"), "ph"));
        Assert.True(accessor.ContainsText(new TextRow(1, "Alpha"), "ALP"));
        Assert.False(accessor.ContainsText(new TextRow(1, null), "a"));
        Assert.True(accessor.ContainsText(new TextRow(1, null), ""));
        Assert.False(accessor.ContainsText(new TextRow(1, ""), "a"));
        Assert.True(accessor.ContainsText(new TextRow(1, ""), ""));

        var hits = 0;
        for (var pass = 0; pass < 2; pass++)
        {
            var before = GC.GetAllocatedBytesForCurrentThread();
            for (var i = 0; i < 1000; i++)
                if (accessor.ContainsText(TextRows[i % TextRows.Length], "a")) hits++;
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            if (pass == 1)
                Assert.True(allocated < 512, $"ContainsText allocated {allocated} bytes over 1000 calls.");
        }
        Assert.True(hits > 0);
    }

    [Fact]
    public void TypedCompare_DoesNotAllocate()
    {
        var accessor = DataGridColumnValue.For((NumberRow r) => r.Score);
        var sum = 0;
        for (var i = 0; i < NumberRows.Length; i++)
            sum += accessor.Compare(NumberRows[i], NumberRows[(i + 1) % NumberRows.Length]);
        Assert.NotEqual(0, sum);

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 1000; i++)
            sum += accessor.Compare(NumberRows[i % NumberRows.Length], NumberRows[(i + 1) % NumberRows.Length]);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True(allocated < 512, $"Compare allocated {allocated} bytes over 1000 calls.");
        Assert.True(sum != 0);
    }

    [Fact]
    public void TypedFilterPredicates_DoNotAllocatePerRow()
    {
        var row = NumberRows;
        var text = TextRows;
        var dates = DateRows;

        var intPredicate = DataGridColumnValue.For((NumberRow r) => r.Score)
            .CreateFilterPredicate(new DataGridFilter("Score", FilterOperator.Between, "10", "90"), ColumnDataType.Number);
        var decimalPredicate = DataGridColumnValue.For((NumberRow r) => r.Amount)
            .CreateFilterPredicate(new DataGridFilter("Amount", FilterOperator.GreaterThan, "85.0"), ColumnDataType.Number);
        var datePredicate = DataGridColumnValue.For((DateRow r) => r.When)
            .CreateFilterPredicate(new DataGridFilter("When", FilterOperator.GreaterThan, "2026-01-01"), ColumnDataType.DateTime);
        var timePredicate = DataGridColumnValue.For((DateRow r) => r.Time)
            .CreateFilterPredicate(new DataGridFilter("Time", FilterOperator.Between, "09:00", "13:30"), ColumnDataType.Time);
        var boolPredicate = DataGridColumnValue.For((DateRow r) => r.Active)
            .CreateFilterPredicate(new DataGridFilter("Active", FilterOperator.Equals, "true"), ColumnDataType.Boolean);
        var stringPredicate = DataGridColumnValue.For((TextRow r) => r.Name)
            .CreateFilterPredicate(new DataGridFilter("Name", FilterOperator.Contains, "a"), ColumnDataType.Text);
        var nullablePredicate = DataGridColumnValue.For((NumberRow r) => r.Optional)
            .CreateFilterPredicate(new DataGridFilter("Optional", FilterOperator.GreaterThan, "0"), ColumnDataType.Number);

        Assert.NotNull(intPredicate);
        Assert.NotNull(decimalPredicate);
        Assert.NotNull(datePredicate);
        Assert.NotNull(timePredicate);
        Assert.NotNull(boolPredicate);
        Assert.NotNull(stringPredicate);
        Assert.NotNull(nullablePredicate);

        var hits = 0;
        for (var i = 0; i < 200; i++)
        {
            foreach (var r in row) { if (intPredicate(r)) hits++; if (decimalPredicate(r)) hits++; if (nullablePredicate(r)) hits++; }
            foreach (var r in dates) { if (datePredicate(r)) hits++; if (timePredicate(r)) hits++; if (boolPredicate(r)) hits++; }
            foreach (var r in text) if (stringPredicate(r)) hits++;
        }
        Assert.True(hits > 0);

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 200; i++)
        {
            foreach (var r in row) { if (intPredicate(r)) hits++; if (decimalPredicate(r)) hits++; if (nullablePredicate(r)) hits++; }
            foreach (var r in dates) { if (datePredicate(r)) hits++; if (timePredicate(r)) hits++; if (boolPredicate(r)) hits++; }
            foreach (var r in text) if (stringPredicate(r)) hits++;
        }
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True(allocated < 512, $"Typed predicates allocated {allocated} bytes over the row loop.");
        Assert.True(hits > 0);
    }

    [Fact]
    public void Pipeline_TypedSortAndFilterAllocateLessThanTheBoxedPath()
    {
        const int count = 1000;
        var rows = Enumerable.Range(0, count)
            .Select(i => new NumberRow(i, count - i, i * 0.5m, i, 0.1f, i, i % 3 == 0 ? null : i))
            .ToArray();
        var boxed = (Func<NumberRow, object?>)(r => r.Score);
        var untypedStrategies = new DataGridColumnStrategies<NumberRow>
        {
            SortSelectors = new Dictionary<string, Func<NumberRow, object?>> { ["Score"] = boxed },
            FilterSelectors = new Dictionary<string, Func<NumberRow, object?>> { ["Score"] = boxed },
            ColumnTypes = new Dictionary<string, ColumnDataType> { ["Score"] = ColumnDataType.Number },
        };
        var typedStrategies = new DataGridColumnStrategies<NumberRow>
        {
            SortSelectors = untypedStrategies.SortSelectors,
            FilterSelectors = untypedStrategies.FilterSelectors,
            ColumnTypes = untypedStrategies.ColumnTypes,
            ColumnValues = new Dictionary<string, IDataGridColumnValue<NumberRow>>
            {
                ["Score"] = DataGridColumnValue.For((NumberRow r) => r.Score),
            },
        };
        var sort = new[] { new DataGridSort("Score", SortDirection.Ascending) };
        var filter = new[] { new DataGridFilter("Score", FilterOperator.GreaterThan, "500") };

        void WarmSort(DataGridColumnStrategies<NumberRow> s) =>
            DataGridPipeline<NumberRow>.Execute(rows, sort, [], null, null, null, null, 0, int.MaxValue, s);
        void WarmFilter(DataGridColumnStrategies<NumberRow> s) =>
            DataGridPipeline<NumberRow>.Execute(rows, [], filter, null, null, null, null, 0, int.MaxValue, s);
        WarmSort(untypedStrategies); WarmSort(typedStrategies);
        WarmFilter(untypedStrategies); WarmFilter(typedStrategies);

        static long Measure(Action action, int runs)
        {
            var before = GC.GetAllocatedBytesForCurrentThread();
            for (var i = 0; i < runs; i++) action();
            return GC.GetAllocatedBytesForCurrentThread() - before;
        }

        const int runs = 5;
        var untypedSort = Measure(() => WarmSort(untypedStrategies), runs);
        var typedSort = Measure(() => WarmSort(typedStrategies), runs);
        Assert.True(untypedSort - typedSort >= runs * count * 12L,
            $"Typed sort allocated {typedSort} bytes vs untyped {untypedSort}; expected at least {runs * count * 12L} bytes less.");

        var untypedFilter = Measure(() => WarmFilter(untypedStrategies), runs);
        var typedFilter = Measure(() => WarmFilter(typedStrategies), runs);
        Assert.True(untypedFilter - typedFilter >= runs * count * 12L,
            $"Typed filter allocated {typedFilter} bytes vs untyped {untypedFilter}; expected at least {runs * count * 12L} bytes less.");
    }
}
