using Bunit;
using Xunit;

namespace Flare.Components.Gantt.Tests;

/// <summary>
/// The axis can hold hundreds of ticks; a drag or selection re-renders the chart many times. The
/// visible sets are filtered once per drawn window and data change, not on every render.
/// </summary>
public sealed class GanttVisibleCacheTests : GanttTestBase
{
    private IRenderedComponent<FlareGantt> SimpleChart() =>
        Chart(p => p.Add(x => x.Rows, new[] { new Node("r") })
            .Add(x => x.Items, new[] { new Work("w", "r", Day(2), Day(4)) }));

    [Fact]
    public void ARepeatedRenderKeepsTheVisibleSets()
    {
        var cut = SimpleChart();
        var builds = cut.Instance.VisibleRebuilds;
        Assert.True(builds > 0, "The visible sets have to be built at least once.");

        cut.Render();
        cut.Render();

        Assert.Equal(builds, cut.Instance.VisibleRebuilds);
    }

    [Fact]
    public void ANewRangeRebuildsTheVisibleSets()
    {
        var cut = SimpleChart();
        var builds = cut.Instance.VisibleRebuilds;

        cut.Render(p => p.Add(x => x.Range, GanttSpan.FromDays(Monday, Day(20))));

        Assert.True(cut.Instance.VisibleRebuilds > builds,
            "A new range produces new ticks and has to be filtered again.");
    }

    [Fact]
    public void TurningVirtualizeOffBringsEveryTickBack()
    {
        var cut = Chart(p => p.Add(x => x.Rows, new[] { new Node("r") }),
            g => g.Add(x => x.Virtualize, true));
        Assert.Empty(cut.FindAll(".flare-gantt__scale-row:not(.flare-gantt__scale-row--major) .flare-gantt__tick"));

        cut.InvokeAsync(() => cut.Instance.Horizontal(240, 80));
        var window = cut.FindAll(".flare-gantt__scale-row:not(.flare-gantt__scale-row--major) .flare-gantt__tick").Count;
        Assert.Equal(6, window);

        // The drawn window belongs to the virtualized session: with Virtualize off the whole axis is drawn,
        // not the last window the cached visible set was built for.
        cut.Render(p => p.Add(x => x.Virtualize, false));
        Assert.Equal(14, cut.FindAll(".flare-gantt__scale-row:not(.flare-gantt__scale-row--major) .flare-gantt__tick").Count);

        // On again with no report yet: the whole-axis set is not a virtualized window, so nothing is drawn
        // until the reattached script reports the view.
        cut.Render(p => p.Add(x => x.Virtualize, true));
        Assert.Empty(cut.FindAll(".flare-gantt__scale-row:not(.flare-gantt__scale-row--major) .flare-gantt__tick"));
    }
}
