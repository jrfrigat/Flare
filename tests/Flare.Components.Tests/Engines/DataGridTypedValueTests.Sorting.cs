using System.Globalization;

namespace Flare.Components.Tests;

// Typed sorting and comparer tests.
public sealed partial class DataGridTypedValueTests
{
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
