using Bunit;
using Flare.Components.Gantt;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Xunit;

namespace Flare.Components.Gantt.Tests;

/// <summary>
/// TASK-1390: a parent re-render with unchanged inputs must not rebuild the row layout or allocate
/// megabytes of row and bar objects. A real change (items, rows, expansion, axis geometry) rebuilds the
/// layout from reused buffers, while selection and scrolling re-render without rebuilding it.
/// </summary>
public sealed class GanttLayoutCacheTests : GanttTestBase
{
    // The measured shape from Alva: a tree of parent rows with many child rows and a task on every leaf.
    private static readonly Node[] ManyRows;
    private static readonly Work[] ManyItems;

    static GanttLayoutCacheTests()
    {
        const int parents = 20;
        const int perParent = 100;
        ManyRows = new Node[parents];
        ManyItems = new Work[parents * perParent];
        var k = 0;
        for (var p = 0; p < parents; p++)
        {
            var children = new Node[perParent];
            for (var c = 0; c < perParent; c++)
            {
                var rowKey = $"r{p}-{c}";
                children[c] = new Node(rowKey);
                ManyItems[k++] = new Work($"w{p}-{c}", rowKey, Day(c % 5), Day(c % 5 + 2), "work", (c % 4) / 4.0);
            }
            ManyRows[p] = new Node($"p{p}", children);
        }
    }

    private IRenderedComponent<GanttHost> UseHost()
    {
        var cut = Render<GanttHost>();
        cut.Render();
        return cut;
    }

    private static FlareGanttPanel<Node, Work> Panel(IRenderedComponent<GanttHost> cut) =>
        cut.FindComponent<FlareGanttPanel<Node, Work>>().Instance;

    [Fact]
    public void ARepeatedRenderKeepsTheLayout()
    {
        var cut = UseHost();
        var host = cut.Instance;
        host.Rows = [new Node("stage", new Node("t1"), new Node("t2")), new Node("other")];
        host.RollupParents = true;
        host.Items =
        [
            new Work("w1", "t1", Day(1), Day(2), "work", 1),
            new Work("w2", "t2", Day(3), Day(6), "work", 0),
        ];
        cut.Render();
        var panel = Panel(cut);
        var builds = panel.LayoutBuilds;
        Assert.True(builds > 0, "The layout has to be built at least once.");
        Assert.Equal(4, cut.FindAll(".flare-gantt__row").Count);
        Assert.Single(cut.FindAll(".flare-gantt__bar--summary"));

        cut.Render();
        cut.Render();

        Assert.Equal(builds, panel.LayoutBuilds);
        Assert.Equal(4, cut.FindAll(".flare-gantt__row").Count);
        Assert.Single(cut.FindAll(".flare-gantt__bar--summary"));
    }

    [Fact]
    public void ARepeatedRenderDoesNotCallTheLayoutProjections()
    {
        var cut = UseHost();
        var host = cut.Instance;
        host.Rows = ManyRows;
        host.RollupParents = true;
        host.Items = ManyItems;
        host.EnableSegments();
        cut.Render();

        var snapshot = host.ProjectionSnapshot();
        cut.Render();
        cut.Render();

        Assert.Equal(snapshot, host.ProjectionSnapshot());
    }

    [Fact]
    public void ANewItemListRebuildsTheLayout()
    {
        var cut = UseHost();
        var host = cut.Instance;
        host.Rows = [new Node("r1")];
        host.Items = [new Work("w1", "r1", Day(1), Day(2))];
        cut.Render();
        var panel = Panel(cut);
        var builds = panel.LayoutBuilds;
        Assert.Single(cut.FindAll(".flare-gantt__bar"));

        host.Items = [new Work("w1", "r1", Day(1), Day(2)), new Work("w2", "r1", Day(3), Day(4))];
        cut.Render();

        Assert.Equal(builds + 1, panel.LayoutBuilds);
        Assert.Equal(2, cut.FindAll(".flare-gantt__bar").Count);
    }

    [Fact]
    public void ANewRowListRebuildsTheLayout()
    {
        var cut = UseHost();
        var host = cut.Instance;
        host.Rows = [new Node("r1")];
        cut.Render();
        var panel = Panel(cut);
        var builds = panel.LayoutBuilds;

        host.Rows = [new Node("r1"), new Node("r2"), new Node("r3")];
        cut.Render();

        Assert.Equal(builds + 1, panel.LayoutBuilds);
        Assert.Equal(3, cut.FindAll(".flare-gantt__row").Count);
    }

    [Fact]
    public void ExpandingARowRebuildsTheLayout()
    {
        var cut = UseHost();
        var host = cut.Instance;
        host.Rows = [new Node("stage", new Node("t1"), new Node("t2"))];
        host.RollupParents = true;
        host.Items = [new Work("w1", "t1", Day(1), Day(2)), new Work("w2", "t2", Day(3), Day(4))];
        cut.Render();
        var panel = Panel(cut);
        var builds = panel.LayoutBuilds;
        Assert.Equal(3, cut.FindAll(".flare-gantt__row").Count);

        cut.Find(".flare-gantt__toggle").Click();

        Assert.Equal(builds + 1, panel.LayoutBuilds);
        Assert.Single(cut.FindAll(".flare-gantt__row"));

        cut.Find(".flare-gantt__toggle").Click();

        Assert.Equal(builds + 2, panel.LayoutBuilds);
        Assert.Equal(3, cut.FindAll(".flare-gantt__row").Count);
    }

    [Fact]
    public void ANewAxisRangeRebuildsTheLayout()
    {
        var cut = UseHost();
        var host = cut.Instance;
        host.Rows = [new Node("r1")];
        host.Items = [new Work("w1", "r1", Day(2), Day(4))];
        cut.Render();
        var panel = Panel(cut);
        var builds = panel.LayoutBuilds;
        var before = cut.Find(".flare-gantt__bar-slot").GetAttribute("style");

        host.Range = GanttSpan.FromDays(Day(-2), Day(13));
        cut.Render();

        Assert.Equal(builds + 1, panel.LayoutBuilds);
        Assert.NotEqual(before, cut.Find(".flare-gantt__bar-slot").GetAttribute("style"));
    }

    [Fact]
    public void ANewRowHeightRebuildsTheLayout()
    {
        var cut = UseHost();
        var host = cut.Instance;
        host.Rows = [new Node("r1")];
        host.Items = [new Work("w1", "r1", Day(2), Day(4))];
        cut.Render();
        var panel = Panel(cut);
        var builds = panel.LayoutBuilds;

        host.RowHeight = 56;
        cut.Render();

        Assert.Equal(builds + 1, panel.LayoutBuilds);
        Assert.Contains("height:46px", cut.Find(".flare-gantt__bar-slot").GetAttribute("style"));
    }

    [Fact]
    public async Task SelectingABarDoesNotRebuildTheLayout()
    {
        var cut = UseHost();
        var host = cut.Instance;
        host.Rows = [new Node("r1")];
        host.Items = [new Work("w1", "r1", Day(2), Day(4)), new Work("w2", "r1", Day(6), Day(8))];
        cut.Render();
        var panel = Panel(cut);
        var builds = panel.LayoutBuilds;
        var gantt = cut.FindComponent<FlareGantt>().Instance;

        await cut.InvokeAsync(() => gantt.Select("w1"));

        Assert.Equal(builds, panel.LayoutBuilds);
        var bar = cut.Find(".flare-gantt__bar[data-key='w1']");
        Assert.Contains(Flare.Css.Classes.Gantt.BarSelected, bar.ClassList);
    }

    [Fact]
    public void ScrollingTheWindowDoesNotRebuildTheLayout()
    {
        var cut = UseHost();
        var host = cut.Instance;
        host.Virtual = true;
        host.RowHeight = 30;
        host.Rows = Enumerable.Range(0, 200).Select(i => new Node($"r{i}")).ToArray();
        cut.Render();
        var panel = Panel(cut);
        var builds = panel.LayoutBuilds;
        var first = cut.Find(".flare-gantt__row").GetAttribute("data-row");

        var id = cut.Find(".flare-gantt__body").GetAttribute("data-panel")!;
        cut.InvokeAsync(() => cut.FindComponent<FlareGantt>().Instance.Visible([id], [3000], [3600]));

        Assert.Equal(builds, panel.LayoutBuilds);
        Assert.NotEqual(first, cut.Find(".flare-gantt__row").GetAttribute("data-row"));
    }

    [Fact]
    public void AReplacedItemInTheSameArrayRebuildsTheLayout()
    {
        var cut = UseHost();
        var host = cut.Instance;
        var items = new[] { new Work("w1", "r1", Day(1), Day(2)) };
        host.Rows = [new Node("r1")];
        host.Items = items;
        cut.Render();
        var panel = Panel(cut);
        var builds = panel.LayoutBuilds;
        var before = cut.Find(".flare-gantt__bar-slot").GetAttribute("style");

        items[0] = items[0] with { Start = Day(4), End = Day(5) };
        cut.Render();

        Assert.Equal(builds + 1, panel.LayoutBuilds);
        Assert.NotEqual(before, cut.Find(".flare-gantt__bar-slot").GetAttribute("style"));
    }

    [Fact]
    public async Task RefreshingRebuildsAfterAProjectionCallbackChanges()
    {
        var cut = UseHost();
        var host = cut.Instance;
        host.Rows = [new Node("r1")];
        host.Items = [new Work("w1", "r1", Day(1), Day(2), "work")];
        cut.Render();
        var panel = Panel(cut);
        var builds = panel.LayoutBuilds;
        Assert.Equal("work", cut.Find(".flare-gantt__bar").GetAttribute("data-kind"));

        host.KindOverride = "urgent";
        await cut.InvokeAsync(() => cut.FindComponent<FlareGantt>().Instance.Refresh());

        Assert.Equal(builds + 1, panel.LayoutBuilds);
        Assert.Equal("urgent", cut.Find(".flare-gantt__bar").GetAttribute("data-kind"));
    }

    [Fact]
    public void ARepeatedRenderWithManyTasksDoesNotAllocateMegabytes()
    {
        // Before TASK-1390 a repeated render allocated ~2.67 MB; after the layout cache it allocates
        // ~0.3-0.4 MB, most of it bUnit's own DOM mirror of the drawn rows (43 of 2000 tasks).
        const long limit = 600_000;
        var cut = UseHost();
        var host = cut.Instance;
        host.Rows = ManyRows;
        host.Items = ManyItems;
        host.RollupParents = true;
        host.EnableSegments();
        host.Virtual = true;
        host.RowHeight = 56;
        cut.Render();
        cut.Render();
        var panel = Panel(cut);
        var builds = panel.LayoutBuilds;

        const int renders = 5;
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < renders; i++) cut.Render();
        var perRender = (GC.GetAllocatedBytesForCurrentThread() - before) / renders;

        Assert.True(perRender < limit,
            $"A repeated render of {ManyItems.Length} tasks allocated {perRender:N0} bytes; expected under {limit:N0}.");
        Assert.Equal(builds, panel.LayoutBuilds);
    }

    [Fact]
    public void AChangedItemListRebuildsFromReusedBuffers()
    {
        // Before TASK-1390 a full rebuild allocated ~2.67 MB; from the pools it allocates ~0.38 MB
        // (bUnit's DOM mirror and the host render included).
        const long limit = 600_000;
        var cut = UseHost();
        var host = cut.Instance;
        host.Rows = ManyRows;
        host.Items = ManyItems;
        host.RollupParents = true;
        host.EnableSegments();
        host.Virtual = true;
        host.RowHeight = 56;
        cut.Render();
        cut.Render();
        var panel = Panel(cut);
        var builds = panel.LayoutBuilds;

        var next = (Work[])ManyItems.Clone();
        next[0] = new Work("w0-0", "r0-0", Day(1), Day(4), "work", 0.5);
        var before = GC.GetAllocatedBytesForCurrentThread();
        host.Items = next;
        cut.Render();
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.Equal(builds + 1, panel.LayoutBuilds);
        Assert.True(allocated < limit,
            $"Rebuilding the layout of {next.Length} tasks allocated {allocated:N0} bytes; expected under {limit:N0}.");
    }

    // A stand-in for a consumer page: its projection callbacks are instance methods, the shape Razor
    // compiles a `t => ...` callback into, and the parameters are fields the test can change between
    // renders, exactly as a page does before calling StateHasChanged.
    private sealed class GanttHost : ComponentBase
    {
        public GanttSpan Range { get; set; } = GanttSpan.FromDays(Monday, Day(13));
        public GanttScale Scale { get; set; } = GanttScale.Day;
        public double UnitWidth { get; set; } = 40;
        public double RowHeight { get; set; } = 30;
        public double BarInset { get; set; } = 5;
        public double LinkGap { get; set; } = 8;
        public bool Virtual { get; set; }
        public bool RollupParents { get; set; }
        public bool ShowCriticalPath { get; set; }
        public string? SelectedKey { get; set; }
        public IEnumerable<Node> Rows { get; set; } = [];
        public IEnumerable<Work> Items { get; set; } = [];
        public IEnumerable<GanttLink>? Links { get; set; }
        public IReadOnlyCollection<GanttLinkType>? LinkTypes { get; set; }
        public IEnumerable<GanttChange>? Suggested { get; set; }
        public IEnumerable<GanttCell>? Cells { get; set; }
        public IEnumerable<GanttRegion>? Regions { get; set; }
        public IEnumerable<GanttMarker>? Markers { get; set; }
        public string SummaryKind { get; set; } = "summary";
        public string? KindOverride { get; set; }

        public int RowKeyCalls;
        public int ChildrenCalls;
        public int SpanCalls;
        public int KindCalls;
        public int LabelCalls;
        public int SegmentsCalls;
        public int ProgressCalls;
        public int ItemKeyCalls;
        public int ItemRowCalls;

        private Dictionary<string, GanttSegment[]>? _segments;

        public void EnableSegments()
        {
            _segments = new Dictionary<string, GanttSegment[]>(StringComparer.Ordinal);
            foreach (var item in Items)
                _segments[item.Key] = [new GanttSegment(item.Kind ?? "work", GanttSpan.FromDays(item.Start, item.End))];
        }

        public (int, int, int, int, int, int, int, int, int) ProjectionSnapshot() =>
            (RowKeyCalls, ChildrenCalls, SpanCalls, KindCalls, LabelCalls, SegmentsCalls, ProgressCalls, ItemKeyCalls, ItemRowCalls);

        private string RowKeyOf(Node row) { RowKeyCalls++; return row.Key; }
        private IEnumerable<Node>? ChildrenOf(Node row) { ChildrenCalls++; return row.Children; }
        private string KeyOf(Work item) { ItemKeyCalls++; return item.Key; }
        private string RowOf(Work item) { ItemRowCalls++; return item.Row; }
        private GanttSpan? SpanOf(Work item) { SpanCalls++; return GanttSpan.FromDays(item.Start, item.End); }
        private string? KindOf(Work item) { KindCalls++; return KindOverride ?? item.Kind; }
        private string? LabelOf(Work item) { LabelCalls++; return item.Key; }
        private double? ProgressOf(Work item) { ProgressCalls++; return item.Done; }
        private IEnumerable<GanttSegment>? SegmentsOf(Work item)
        {
            SegmentsCalls++;
            return _segments is not null && _segments.TryGetValue(item.Key, out var segments) ? segments : null;
        }

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<FlareGantt>(0);
            builder.AddAttribute(1, nameof(FlareGantt.Range), Range);
            builder.AddAttribute(2, nameof(FlareGantt.Scale), Scale);
            builder.AddAttribute(3, nameof(FlareGantt.UnitWidth), UnitWidth);
            builder.AddAttribute(4, nameof(FlareGantt.RowHeight), RowHeight);
            builder.AddAttribute(5, nameof(FlareGantt.BarInset), BarInset);
            builder.AddAttribute(6, nameof(FlareGantt.LinkGap), LinkGap);
            builder.AddAttribute(7, nameof(FlareGantt.Virtual), Virtual);
            builder.AddAttribute(8, nameof(FlareGantt.SelectedKey), SelectedKey);
            builder.AddAttribute(9, nameof(FlareGantt.ChildContent), (RenderFragment)(child =>
            {
                child.OpenComponent<FlareGanttPanel<Node, Work>>(0);
                child.AddAttribute(1, nameof(FlareGanttPanel<Node, Work>.Rows), Rows);
                child.AddAttribute(2, nameof(FlareGanttPanel<Node, Work>.RowKey), (Func<Node, string>)RowKeyOf);
                child.AddAttribute(3, nameof(FlareGanttPanel<Node, Work>.RowChildren), (Func<Node, IEnumerable<Node>?>)ChildrenOf);
                child.AddAttribute(4, nameof(FlareGanttPanel<Node, Work>.Items), Items);
                child.AddAttribute(5, nameof(FlareGanttPanel<Node, Work>.ItemKey), (Func<Work, string>)KeyOf);
                child.AddAttribute(6, nameof(FlareGanttPanel<Node, Work>.ItemRow), (Func<Work, string>)RowOf);
                child.AddAttribute(7, nameof(FlareGanttPanel<Node, Work>.ItemSpan), (Func<Work, GanttSpan?>)SpanOf);
                child.AddAttribute(8, nameof(FlareGanttPanel<Node, Work>.ItemKind), (Func<Work, string?>)KindOf);
                child.AddAttribute(9, nameof(FlareGanttPanel<Node, Work>.ItemLabel), (Func<Work, string?>)LabelOf);
                child.AddAttribute(10, nameof(FlareGanttPanel<Node, Work>.ItemSegments), (Func<Work, IEnumerable<GanttSegment>?>)SegmentsOf);
                child.AddAttribute(11, nameof(FlareGanttPanel<Node, Work>.ItemProgress), (Func<Work, double?>)ProgressOf);
                child.AddAttribute(12, nameof(FlareGanttPanel<Node, Work>.RollupParents), RollupParents);
                child.AddAttribute(13, nameof(FlareGanttPanel<Node, Work>.ShowCriticalPath), ShowCriticalPath);
                child.AddAttribute(14, nameof(FlareGanttPanel<Node, Work>.Suggested), Suggested);
                child.AddAttribute(15, nameof(FlareGanttPanel<Node, Work>.Cells), Cells);
                child.AddAttribute(16, nameof(FlareGanttPanel<Node, Work>.Regions), Regions);
                child.AddAttribute(17, nameof(FlareGanttPanel<Node, Work>.Markers), Markers);
                child.AddAttribute(18, nameof(FlareGanttPanel<Node, Work>.Links), Links);
                child.AddAttribute(19, nameof(FlareGanttPanel<Node, Work>.LinkTypes), LinkTypes);
                child.AddAttribute(20, nameof(FlareGanttPanel<Node, Work>.SummaryKind), SummaryKind);
                child.CloseComponent();
            }));
            builder.CloseComponent();
        }
    }
}
