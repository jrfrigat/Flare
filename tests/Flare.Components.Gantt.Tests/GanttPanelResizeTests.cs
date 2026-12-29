using Bunit;
using Flare.Components.Gantt.Services;
using Flare.Css.Classes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Xunit;
using GanttCss = Flare.Css.Classes.Gantt;

namespace Flare.Components.Gantt.Tests;

/// <summary>
/// Resizable panes: the chart splits a definite height between its panels as shares, a separator between
/// adjacent panels resizes its two neighbours, and the shares travel through PanelSizes / PanelSizesChanged.
/// </summary>
public sealed class GanttPanelResizeTests : GanttTestBase
{
    private const string SplitterNextMin = "data-flare-splitter-next-min";
    private const string SplitterNextMax = "data-flare-splitter-next-max";
    private const string SplitterMin = "data-flare-splitter-min";
    private const string SplitterMax = "data-flare-splitter-max";

    private readonly FakeGanttJs _js = new();

    private IRenderedComponent<PanelsHost> RenderHost()
    {
        Services.AddSingleton<IGanttJsService>(_js);
        return Render<PanelsHost>();
    }

    private static string PaneStyle(IRenderedComponent<PanelsHost> cut, int index) =>
        cut.FindAll($".{GanttCss.Panel}")[index].GetAttribute("style") ?? "";

    private static string SplitterAttribute(IRenderedComponent<PanelsHost> cut, int index, string name) =>
        cut.FindAll($".{GanttCss.PanelSplitter}")[index].GetAttribute(name) ?? "";

    private static Task ResizeAsync(IRenderedComponent<PanelsHost> cut, int index, string size) =>
        cut.InvokeAsync(() => cut.FindComponents<FlareSplitter>()[index].Instance.OnSplitChanged(size));

    [Fact]
    public void The_stacked_layout_adds_no_separator_and_keeps_the_chrome()
    {
        var cut = RenderHost();
        cut.Instance.ResizablePanels = false;
        cut.Render();

        Assert.Empty(cut.FindAll($".{GanttCss.PanelSplitter}"));
        Assert.Single(cut.FindAll($".{GanttCss.PanelsContainer}"));
        Assert.Equal(2, cut.FindAll($".{GanttCss.PanelScroll}").Count);
        Assert.DoesNotContain(GanttCss.PanelsMode, cut.Find($".{GanttCss.Root}").ClassList);
        Assert.DoesNotContain("flex:", PaneStyle(cut, 0));
        Assert.Contains("height:30rem", cut.Find($".{GanttCss.Scroll}").GetAttribute("style"));
    }

    [Fact]
    public void A_height_with_markup_is_not_written_into_the_style()
    {
        var cut = RenderHost();
        cut.Instance.Height = "10px;color:red";
        cut.Render();

        var scroll = cut.Find($".{GanttCss.Scroll}");
        Assert.DoesNotContain("color:red", scroll.GetAttribute("style") ?? "");
        Assert.DoesNotContain("height:10px", scroll.GetAttribute("style") ?? "");

        cut.Instance.Height = "calc(100vh - 4rem)";
        cut.Render();
        Assert.Contains("height:calc(100vh - 4rem)", cut.Find($".{GanttCss.Scroll}").GetAttribute("style"));
    }

    [Fact]
    public void Equal_shares_and_a_separator_that_knows_both_neighbours_bounds()
    {
        var cut = RenderHost();

        Assert.Equal(2, cut.FindAll($".{GanttCss.Panel}").Count);
        Assert.Single(cut.FindAll($".{GanttCss.PanelSplitter}"));
        Assert.Contains(GanttCss.PanelsMode, cut.Find($".{GanttCss.Root}").ClassList);
        Assert.Contains("flex:0.5 1 0;min-height:60px;", PaneStyle(cut, 0));
        Assert.Contains("flex:0.5 1 0;min-height:60px;", PaneStyle(cut, 1));
        Assert.Matches(@"--_gantt-panel-rev:\d+", PaneStyle(cut, 0));

        var splitter = cut.Find($".{GanttCss.PanelSplitter}");
        Assert.Equal("separator", splitter.GetAttribute("role"));
        Assert.Equal("0", splitter.GetAttribute("tabindex"));
        Assert.Equal("vertical", splitter.GetAttribute("data-flare-splitter-orientation"));
        Assert.Equal("60px", splitter.GetAttribute(SplitterMin));
        Assert.Equal("60px", splitter.GetAttribute(SplitterNextMin));
        Assert.Null(splitter.GetAttribute(SplitterMax));
        Assert.Null(splitter.GetAttribute(SplitterNextMax));
        Assert.False(string.IsNullOrWhiteSpace(splitter.GetAttribute("aria-label")));
        Assert.Contains(GanttCss.PanelSplitter, splitter.ClassList);
        // The handle takes its thickness and colours from the theme tokens through the stylesheet, not inline styles.
        Assert.True(string.IsNullOrEmpty(splitter.GetAttribute("style")));
    }

    [Fact]
    public void Three_panels_split_into_equal_thirds_with_two_separators()
    {
        var cut = RenderHost();
        cut.Instance.ShowThird = true;
        cut.Render();

        cut.WaitForAssertion(() =>
        {
            Assert.Equal(3, cut.FindAll($".{GanttCss.Panel}").Count);
            Assert.Equal(2, cut.FindAll($".{GanttCss.PanelSplitter}").Count);
            Assert.All(Enumerable.Range(0, 3), i => Assert.Contains("flex:0.3333 1 0;min-height:60px;", PaneStyle(cut, i)));
        });
    }

    [Fact]
    public void Panel_sizes_set_the_shares_and_missing_panels_take_the_rest_equally()
    {
        var cut = RenderHost();
        cut.Instance.PanelSizes = new Dictionary<string, double> { ["tasks"] = 0.6 };
        cut.Render();

        cut.WaitForAssertion(() =>
        {
            Assert.Contains("flex:0.6 1 0", PaneStyle(cut, 0));
            Assert.Contains("flex:0.4 1 0", PaneStyle(cut, 1));
        });

        cut.Instance.PanelSizes = new Dictionary<string, double> { ["tasks"] = 0.2, ["people"] = 0.8 };
        cut.Render();

        cut.WaitForAssertion(() =>
        {
            Assert.Contains("flex:0.2 1 0", PaneStyle(cut, 0));
            Assert.Contains("flex:0.8 1 0", PaneStyle(cut, 1));
        });
    }

    [Fact]
    public void Panel_bounds_reach_the_style_and_the_separator_and_bad_text_is_ignored()
    {
        var cut = RenderHost();
        cut.Instance.TasksMin = "120px";
        cut.Instance.TasksMax = "10px";
        cut.Instance.PeopleMin = "abc";
        cut.Instance.PeopleMax = "400px";
        cut.Render();

        cut.WaitForAssertion(() =>
        {
            Assert.Contains("min-height:120px;max-height:120px", PaneStyle(cut, 0));
            Assert.Contains("min-height:60px;max-height:400px", PaneStyle(cut, 1));
        });
        Assert.Equal("120px", SplitterAttribute(cut, 0, SplitterMin));
        Assert.Equal("120px", SplitterAttribute(cut, 0, SplitterMax));
        Assert.Equal("60px", SplitterAttribute(cut, 0, SplitterNextMin));
        Assert.Equal("400px", SplitterAttribute(cut, 0, SplitterNextMax));
    }

    [Fact]
    public void Duplicate_panel_keys_are_refused()
    {
        Services.AddSingleton<IGanttJsService>(_js);
        var exception = Assert.ThrowsAny<Exception>(() =>
            Render<PanelsHost>(p => p.Add(x => x.PeopleKey, "tasks")));
        Assert.Contains("tasks", exception.ToString());
    }

    [Fact]
    public async Task Dragging_reports_the_pair_shares_in_uncontrolled_mode_and_keeps_them_on_the_same_parameters()
    {
        var cut = RenderHost();
        _js.View.PanelsHeight = 600;

        await ResizeAsync(cut, 0, "360px");

        cut.WaitForAssertion(() =>
        {
            Assert.Contains("flex:0.6 1 0", PaneStyle(cut, 0));
            Assert.Contains("flex:0.4 1 0", PaneStyle(cut, 1));
        });

        // A parent re-render without a changed PanelSizes parameter keeps the shares dragged in the browser.
        cut.Render();
        Assert.Contains("flex:0.6 1 0", PaneStyle(cut, 0));
        Assert.Contains("flex:0.4 1 0", PaneStyle(cut, 1));

        cut.Instance.PanelSizes = new Dictionary<string, double> { ["tasks"] = 0.7, ["people"] = 0.3 };
        cut.Render();
        cut.WaitForAssertion(() => Assert.Contains("flex:0.7 1 0", PaneStyle(cut, 0)));

        await ResizeAsync(cut, 0, "240px");
        cut.WaitForAssertion(() =>
        {
            Assert.Contains("flex:0.4 1 0", PaneStyle(cut, 0));
            Assert.Contains("flex:0.6 1 0", PaneStyle(cut, 1));
        });

        // The same dictionary content is not a new instruction.
        cut.Render();
        Assert.Contains("flex:0.4 1 0", PaneStyle(cut, 0));

        cut.Instance.PanelSizes = new Dictionary<string, double> { ["tasks"] = 0.25, ["people"] = 0.75 };
        cut.Render();
        cut.WaitForAssertion(() => Assert.Contains("flex:0.25 1 0", PaneStyle(cut, 0)));
    }

    [Fact]
    public async Task Controlled_sizes_raise_an_event_and_adopt_what_the_parent_sends_back()
    {
        var cut = RenderHost();
        cut.Instance.BindSizes = true;
        cut.Instance.AcceptSizes = true;
        cut.Render();
        _js.View.PanelsHeight = 600;

        await ResizeAsync(cut, 0, "360px");

        cut.WaitForAssertion(() =>
        {
            Assert.Equal(1, cut.Instance.SizeEvents);
            Assert.NotNull(cut.Instance.LastSizes);
            Assert.Equal(0.6, cut.Instance.LastSizes!["tasks"], 3);
            Assert.Equal(0.4, cut.Instance.LastSizes["people"], 3);
            Assert.Contains("flex:0.6 1 0", PaneStyle(cut, 0));
            Assert.Contains("flex:0.4 1 0", PaneStyle(cut, 1));
        });

        await ResizeAsync(cut, 0, "420px");
        cut.WaitForAssertion(() =>
        {
            Assert.Equal(2, cut.Instance.SizeEvents);
            Assert.Equal(0.7, cut.Instance.LastSizes!["tasks"], 3);
            Assert.Equal(0.3, cut.Instance.LastSizes["people"], 3);
            Assert.Contains("flex:0.7 1 0", PaneStyle(cut, 0));
        });
    }

    [Fact]
    public async Task A_controlled_chart_keeps_the_parents_share_when_the_parent_declines()
    {
        var cut = RenderHost();
        cut.Instance.BindSizes = true;
        cut.Instance.AcceptSizes = false;
        cut.Instance.PanelSizes = new Dictionary<string, double> { ["tasks"] = 0.5, ["people"] = 0.5 };
        cut.Render();
        _js.View.PanelsHeight = 600;

        await ResizeAsync(cut, 0, "360px");

        cut.WaitForAssertion(() =>
        {
            Assert.Equal(1, cut.Instance.SizeEvents);
            Assert.Equal(0.6, cut.Instance.LastSizes!["tasks"], 3);
            Assert.Contains("flex:0.5 1 0", PaneStyle(cut, 0));
            Assert.Contains("flex:0.5 1 0", PaneStyle(cut, 1));
            Assert.Contains("--_gantt-panel-rev:1", PaneStyle(cut, 0));
        });
    }

    [Fact]
    public void Added_panels_take_a_share_and_removed_panels_hand_it_back()
    {
        var cut = RenderHost();
        cut.Instance.ShowPeople = false;
        cut.Instance.ShowThird = false;
        cut.Render();

        cut.WaitForAssertion(() =>
        {
            Assert.Single(cut.FindAll($".{GanttCss.Panel}"));
            Assert.Contains("flex:1 1 0", PaneStyle(cut, 0));
        });

        cut.Instance.ShowPeople = true;
        cut.Render();
        cut.WaitForAssertion(() =>
        {
            Assert.Equal(2, cut.FindAll($".{GanttCss.Panel}").Count);
            Assert.Single(cut.FindAll($".{GanttCss.PanelSplitter}"));
            Assert.Contains("flex:0.5 1 0", PaneStyle(cut, 0));
            Assert.Contains("flex:0.5 1 0", PaneStyle(cut, 1));
        });

        cut.Instance.ShowThird = true;
        cut.Render();
        cut.WaitForAssertion(() =>
        {
            Assert.Equal(3, cut.FindAll($".{GanttCss.Panel}").Count);
            Assert.Equal(2, cut.FindAll($".{GanttCss.PanelSplitter}").Count);
            Assert.All(Enumerable.Range(0, 3), i => Assert.Contains("flex:0.3333 1 0", PaneStyle(cut, i)));
        });

        cut.Instance.ShowPeople = false;
        cut.Render();
        cut.WaitForAssertion(() =>
        {
            Assert.Equal(2, cut.FindAll($".{GanttCss.Panel}").Count);
            Assert.Single(cut.FindAll($".{GanttCss.PanelSplitter}"));
            Assert.Contains("flex:0.5 1 0", PaneStyle(cut, 0));
            Assert.Contains("flex:0.5 1 0", PaneStyle(cut, 1));
        });
    }

    [Fact]
    public void Visible_windows_are_forgotten_when_a_panel_leaves()
    {
        var cut = RenderHost();
        var ids = cut.FindAll($".{GanttCss.Body}").Select(b => b.GetAttribute("data-panel")!).ToArray();
        Assert.Equal(2, ids.Length);

        cut.InvokeAsync(() => cut.FindComponent<FlareGantt>().Instance.Visible(ids, [0, 0], [200, 200]));
        Assert.Equal(2, cut.FindComponent<FlareGantt>().Instance.VisibleWindows);

        cut.Instance.ShowPeople = false;
        cut.Render();
        cut.WaitForAssertion(() => Assert.Equal(1, cut.FindComponent<FlareGantt>().Instance.VisibleWindows));
    }

    [Fact]
    public void Virtualization_draws_a_window_per_pane_around_its_own_scrollport()
    {
        var cut = RenderHost();
        cut.Instance.Virtual = true;
        cut.Instance.RowCount = 300;
        cut.Render();

        var bodies = cut.FindAll($".{GanttCss.Body}");
        var ids = bodies.Select(b => b.GetAttribute("data-panel")!).ToArray();
        cut.InvokeAsync(() => cut.FindComponent<FlareGantt>().Instance.Visible(ids, [4000, 0], [4200, 60]));

        cut.WaitForAssertion(() =>
        {
            var tasks = cut.FindAll($".{GanttCss.Body}")[0];
            var people = cut.FindAll($".{GanttCss.Body}")[1];
            var taskRows = tasks.QuerySelectorAll($".{GanttCss.Row}").Select(r => r.GetAttribute("data-row")).ToArray();
            var peopleRows = people.QuerySelectorAll($".{GanttCss.Row}").Select(r => r.GetAttribute("data-row")).ToArray();

            Assert.InRange(taskRows.Length, 1, 99);
            Assert.DoesNotContain("t0", taskRows);
            Assert.Equal("3390px", tasks.QuerySelector($".{GanttCss.Spacer}")?.GetAttribute("style")?.Replace("height:", ""));
            Assert.InRange(peopleRows.Length, 1, 99);
            Assert.Contains("p0", peopleRows);
        });
    }

    private sealed class FakeGanttJs : IGanttJsService
    {
        public FakeView View { get; } = new();

        public ValueTask<IGanttView?> AttachAsync(ElementReference root, DotNetObjectReference<FlareGantt> dotNetRef, bool virtualize, bool endless) =>
            ValueTask.FromResult<IGanttView?>(View);

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class FakeView : IGanttView
    {
        public double PanelsHeight { get; set; } = 600;

        public ValueTask ScrollToAsync(double x) => ValueTask.CompletedTask;

        public ValueTask ShiftAsync(double pixels) => ValueTask.CompletedTask;

        public ValueTask<double?> PointerXAsync() => ValueTask.FromResult<double?>(null);

        public ValueTask FocusItemAsync(string key) => ValueTask.CompletedTask;

        public ValueTask<double> PanelsHeightAsync() => ValueTask.FromResult(PanelsHeight);

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class PanelsHost : ComponentBase
    {
        private static readonly Func<Node, string> KeyOf = row => row.Key;
        private static readonly GanttSpan Range = GanttSpan.FromDays(new DateOnly(2026, 10, 12), new DateOnly(2026, 10, 25));

        public bool ResizablePanels { get; set; } = true;
        public string? Height { get; set; } = "30rem";
        public IReadOnlyDictionary<string, double>? PanelSizes { get; set; }
        public bool BindSizes { get; set; }
        public bool AcceptSizes { get; set; } = true;
        public bool ShowPeople { get; set; } = true;
        public bool ShowThird { get; set; }
        public bool Virtual { get; set; }
        public int RowCount { get; set; } = 3;
        public string? TasksMin { get; set; }
        public string? TasksMax { get; set; }
        public string? PeopleMin { get; set; }
        public string? PeopleMax { get; set; }
        public string? ThirdMin { get; set; }
        public string? ThirdMax { get; set; }
        [Parameter] public string PeopleKey { get; set; } = "people";
        public IReadOnlyDictionary<string, double>? LastSizes { get; private set; }
        public int SizeEvents { get; private set; }

        private Task OnSizesChanged(IReadOnlyDictionary<string, double>? sizes)
        {
            SizeEvents++;
            LastSizes = sizes is null ? null : new Dictionary<string, double>(sizes);
            if (AcceptSizes) PanelSizes = LastSizes;
            return Task.CompletedTask;
        }

        private static Node[] Rows(string prefix, int count)
        {
            var rows = new Node[count];
            for (var i = 0; i < count; i++) rows[i] = new Node($"{prefix}{i}");
            return rows;
        }

        private static RenderFragment Label(string text) => builder => builder.AddContent(0, text);

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<FlareGantt>(0);
            builder.AddAttribute(1, nameof(FlareGantt.Range), Range);
            builder.AddAttribute(2, nameof(FlareGantt.Scale), GanttScale.Day);
            builder.AddAttribute(3, nameof(FlareGantt.UnitWidth), 40d);
            builder.AddAttribute(4, nameof(FlareGantt.RowHeight), 30d);
            builder.AddAttribute(5, nameof(FlareGantt.Height), Height);
            builder.AddAttribute(6, nameof(FlareGantt.ResizablePanels), ResizablePanels);
            builder.AddAttribute(7, nameof(FlareGantt.PanelSizes), PanelSizes);
            builder.AddAttribute(8, nameof(FlareGantt.PanelSizesChanged),
                BindSizes ? EventCallback.Factory.Create<IReadOnlyDictionary<string, double>?>(this, OnSizesChanged) : default);
            builder.AddAttribute(9, nameof(FlareGantt.Virtual), Virtual);
            builder.AddAttribute(10, nameof(FlareGantt.ChildContent), (RenderFragment)(child =>
            {
                child.OpenComponent<FlareGanttPanel<Node, Work>>(0);
                child.AddAttribute(1, nameof(FlareGanttPanel<Node, Work>.Rows), Rows("t", RowCount));
                child.AddAttribute(2, nameof(FlareGanttPanel<Node, Work>.RowKey), KeyOf);
                child.AddAttribute(3, nameof(FlareGanttPanel<Node, Work>.PanelKey), "tasks");
                child.AddAttribute(4, nameof(FlareGanttPanel<Node, Work>.MinHeight), TasksMin);
                child.AddAttribute(5, nameof(FlareGanttPanel<Node, Work>.MaxHeight), TasksMax);
                child.AddAttribute(6, nameof(FlareGanttPanel<Node, Work>.Header), Label("Tasks"));
                child.CloseComponent();

                if (ShowPeople)
                {
                    child.OpenComponent<FlareGanttPanel<Node, Work>>(10);
                    child.AddAttribute(11, nameof(FlareGanttPanel<Node, Work>.Rows), Rows("p", RowCount));
                    child.AddAttribute(12, nameof(FlareGanttPanel<Node, Work>.RowKey), KeyOf);
                    child.AddAttribute(13, nameof(FlareGanttPanel<Node, Work>.PanelKey), PeopleKey);
                    child.AddAttribute(14, nameof(FlareGanttPanel<Node, Work>.MinHeight), PeopleMin);
                    child.AddAttribute(15, nameof(FlareGanttPanel<Node, Work>.MaxHeight), PeopleMax);
                    child.AddAttribute(16, nameof(FlareGanttPanel<Node, Work>.Header), Label("People"));
                    child.CloseComponent();
                }

                if (ShowThird)
                {
                    child.OpenComponent<FlareGanttPanel<Node, Work>>(20);
                    child.AddAttribute(21, nameof(FlareGanttPanel<Node, Work>.Rows), Rows("x", RowCount));
                    child.AddAttribute(22, nameof(FlareGanttPanel<Node, Work>.RowKey), KeyOf);
                    child.AddAttribute(23, nameof(FlareGanttPanel<Node, Work>.PanelKey), "third");
                    child.AddAttribute(24, nameof(FlareGanttPanel<Node, Work>.MinHeight), ThirdMin);
                    child.AddAttribute(25, nameof(FlareGanttPanel<Node, Work>.MaxHeight), ThirdMax);
                    child.AddAttribute(26, nameof(FlareGanttPanel<Node, Work>.Header), Label("Third"));
                    child.CloseComponent();
                }
            }));
            builder.CloseComponent();
        }
    }
}
