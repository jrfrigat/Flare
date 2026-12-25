using System.Globalization;
using AngleSharp.Dom;
using Bunit;
using Flare.Abstractions;
using Flare.Components.LikeC4;
using Flare.Theming;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Like4Css = Flare.Css.Classes.LikeC4;

namespace Flare.Components.LikeC4.Tests;

public sealed class LikeC4RenderTests : LikeC4TestBase
{
    private static IElement ButtonByText(IRenderedComponent<FlareLikeC4> cut, string text) =>
        cut.FindAll("button").First(button => button.TextContent.Trim() == text);

    [Fact]
    public void RendersToolbarSceneLegendAndDetails()
    {
        var cut = Viewer();

        Assert.NotNull(cut.Find($".{Like4Css.Root}"));
        Assert.Equal(5, cut.FindAll($"[data-flc4-node]").Count);
        var edges = cut.FindAll("path[data-flc4-edge]");
        Assert.Equal(3, edges.Count);
        Assert.Contains(edges, edge => edge.GetAttribute("data-line") == "dashed");
        Assert.Equal(2, cut.FindAll("marker").Count);
        Assert.Equal(6, cut.FindAll($".{Like4Css.LegendItem}").Count);

        var orders = cut.Find("[data-flc4-node='orders']");
        Assert.Contains(Like4Css.NodeContainer, orders.ClassList);
        Assert.Equal("primary", orders.GetAttribute("data-tone"));
        Assert.Equal("service", orders.GetAttribute("data-shape"));
        Assert.Equal("large", orders.GetAttribute("data-size"));
        var database = cut.Find("[data-flc4-node='db']");
        Assert.Equal("cylinder", database.GetAttribute("data-shape"));
        Assert.Equal("success", database.GetAttribute("data-tone"));

        Assert.NotNull(ButtonByText(cut, LikeC4Strings.Overview));
        Assert.NotNull(ButtonByText(cut, LikeC4Strings.Containers));
        Assert.NotNull(ButtonByText(cut, LikeC4Strings.Components));
        Assert.NotNull(ButtonByText(cut, LikeC4Strings.Details));
        Assert.Equal("100%", cut.Find($".{Like4Css.ZoomValue}").TextContent.Trim());

        cut.Find("[data-flc4-node='orders'] > [role='button']").Click();

        var panel = cut.Find($".{Like4Css.Panel}");
        Assert.Contains("order-service", panel.TextContent);
        Assert.Contains("Takes orders from the shop.", panel.TextContent);
        Assert.Contains("One transaction per change", panel.TextContent);
        Assert.Contains("#dead", panel.TextContent);
        Assert.Single(cut.FindAll($".{Like4Css.NodeSelected}"));

        cut.Find("[data-flc4-node='orders.api'] [role='button']").Click();
        Assert.True(cut.Find("[data-flc4-node='shop']").ClassList.Contains(Like4Css.NodeRelated));
        Assert.True(cut.Find("[data-flc4-node='db']").ClassList.Contains(Like4Css.NodeRelated));
    }

    [Fact]
    public void SelectingAComponentShowsMetadataRelationshipsAndFlows()
    {
        var cut = Viewer();

        cut.Find("[data-flc4-node='orders.api'] [role='button']").Click();

        var panel = cut.Find($".{Like4Css.Panel}");
        Assert.Contains("OrdersController.cs", panel.TextContent);
        Assert.Contains(LikeC4Strings.Outgoing, panel.TextContent);
        Assert.Contains(LikeC4Strings.Incoming, panel.TextContent);
        Assert.Contains("Place an order", panel.TextContent);

        var outgoing = cut.FindAll($"button.{Like4Css.PanelLink}")
            .First(button => button.TextContent.Contains("save", StringComparison.Ordinal));
        outgoing.Click();

        Assert.Contains("Orders database", cut.Find($".{Like4Css.PanelTitle}").TextContent);
        Assert.Single(cut.FindAll($".{Like4Css.NodeSelected}"));
    }

    [Fact]
    public void ClickingAnEdgeSelectsTheRelationshipAndShowsItsDetails()
    {
        var selections = new List<LikeC4Selection>();
        var cut = Viewer(p => p.Add(x => x.SelectionChanged, (LikeC4Selection selection) => selections.Add(selection)));

        cut.Find("path[data-flc4-edge][data-line='dashed']").Click();

        var selected = Assert.Single(selections);
        Assert.Equal(LikeC4SelectionKind.Relationship, selected.Kind);
        var panel = cut.Find($".{Like4Css.Panel}");
        Assert.Contains("save", panel.TextContent);
        Assert.Single(cut.FindAll($".{Like4Css.EdgeActive}"));
        Assert.Equal(2, cut.FindAll($".{Like4Css.EdgeDimmed}").Count);
    }

    [Fact]
    public async Task FlowShowsItsStepsAndSelectsTheActiveStep()
    {
        var cut = Viewer();

        await cut.InvokeAsync(() => cut.Instance.SetFlowAsync("checkout").AsTask());

        cut.WaitForAssertion(() =>
        {
            Assert.Equal(2, cut.FindAll($"path.{Like4Css.EdgeFlow}").Count);
            Assert.Contains("Place an order", cut.Find($".{Like4Css.Panel}").TextContent);
        });
        Assert.Equal(2, cut.FindAll($"button.{Like4Css.FlowStep}").Count);

        cut.FindAll($"button.{Like4Css.FlowStep}")[0].Click();

        cut.WaitForAssertion(() =>
            Assert.Single(cut.FindAll($"button.{Like4Css.FlowStepActive}")));
        Assert.Contains("201 with id", cut.Find($".{Like4Css.Panel}").TextContent);
    }

    [Fact]
    public async Task ChangingViewClearsActiveFlowAndAppliesView()
    {
        var viewChanges = new List<string?>();
        var flowChanges = new List<string?>();
        var cut = Viewer(p => p
            .Add(x => x.ViewIdChanged, (string? id) => viewChanges.Add(id))
            .Add(x => x.FlowIdChanged, (string? id) => flowChanges.Add(id)));
        cut.Render(p => p.Add(x => x.Source, Sample).Add(x => x.FlowId, "checkout"));
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll($"path.{Like4Css.EdgeFlow}").Count()));

        await cut.InvokeAsync(() => cut.Instance.SetViewAsync("internals").AsTask());

        Assert.Equal(new string?[] { null }, flowChanges);
        Assert.Equal(new string?[] { "internals" }, viewChanges);
        cut.Render(p => p.Add(x => x.Source, Sample)
            .Add(x => x.FlowId, (string?)null)
            .Add(x => x.ViewId, "internals"));
        cut.WaitForAssertion(() =>
        {
            Assert.Equal(3, cut.FindAll("[data-flc4-node]").Count);
            Assert.Empty(cut.FindAll($"path.{Like4Css.EdgeFlow}"));
        });
    }

    [Fact]
    public async Task UncontrolledViewChangeClearsFlowAndFlowSelectShowsNoFlow()
    {
        var cut = Viewer();
        Assert.Contains(LikeC4Strings.NoFlow, cut.FindAll("[role='combobox']")[1].TextContent);

        await cut.InvokeAsync(() => cut.Instance.SetFlowAsync("checkout").AsTask());
        cut.WaitForAssertion(() =>
        {
            Assert.Equal(2, cut.FindAll($"path.{Like4Css.EdgeFlow}").Count());
            Assert.Contains("Place an order", cut.FindAll("[role='combobox']")[1].TextContent);
        });

        await cut.InvokeAsync(() => cut.Instance.SetViewAsync("internals").AsTask());
        cut.WaitForAssertion(() =>
        {
            Assert.Equal(3, cut.FindAll("[data-flc4-node]").Count);
            Assert.Empty(cut.FindAll($"path.{Like4Css.EdgeFlow}"));
            Assert.Contains(LikeC4Strings.NoFlow, cut.FindAll("[role='combobox']")[1].TextContent);
        });
    }

    [Fact]
    public void DoubleClickFocusesConnectionsAndBackHistoryReturns()
    {
        var cut = Viewer();

        cut.Find("[data-flc4-node='orders.api'] [role='button']")
            .TriggerEvent("ondblclick", new MouseEventArgs());

        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll("[data-flc4-node]").Count));
        Assert.Contains("Order API", cut.Find($".{Like4Css.FocusTitle}").TextContent);
        Assert.True(cut.Find("[data-flc4-node='db']").ClassList.Contains(Like4Css.NodeRelated));

        cut.FindAll($"button.{Like4Css.PanelLink}")
            .First(button => button.TextContent.Contains("save", StringComparison.Ordinal)).Click();
        cut.WaitForAssertion(() =>
            Assert.Contains("Orders database", cut.Find($".{Like4Css.FocusTitle}").TextContent));

        cut.FindAll($".{Like4Css.Toolbar} button")[0].Click();
        cut.WaitForAssertion(() =>
            Assert.Contains("Order API", cut.Find($".{Like4Css.FocusTitle}").TextContent));

        ButtonByText(cut, LikeC4Strings.ShowAll).Click();
        cut.WaitForAssertion(() => Assert.Equal(5, cut.FindAll("[data-flc4-node]").Count));
    }

    [Fact]
    public async Task FocusEventsReportChangesAndControlledParametersDriveTheView()
    {
        var focusChanges = new List<string?>();
        var viewChanges = new List<string?>();
        var flowChanges = new List<string?>();
        var cut = Viewer(p => p
            .Add(x => x.FocusIdChanged, (string? id) => focusChanges.Add(id))
            .Add(x => x.ViewIdChanged, (string? id) => viewChanges.Add(id))
            .Add(x => x.FlowIdChanged, (string? id) => flowChanges.Add(id)));

        cut.Find("[data-flc4-node='orders.api'] [role='button']")
            .TriggerEvent("ondblclick", new MouseEventArgs());
        cut.WaitForAssertion(() => Assert.Equal(["orders.api"], focusChanges));

        cut.Render(p => p.Add(x => x.Source, Sample).Add(x => x.FocusId, (string?)null));
        cut.Find($"[data-flc4-node='orders.api'] [role='button']")
            .TriggerEvent("ondblclick", new MouseEventArgs());
        cut.WaitForAssertion(() => Assert.Equal(["orders.api", "orders.api"], focusChanges));
        cut.Render(p => p.Add(x => x.Source, Sample).Add(x => x.FocusId, "orders.api"));
        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll("[data-flc4-node]").Count));

        await cut.InvokeAsync(() => cut.Instance.SetViewAsync("internals").AsTask());
        Assert.Equal(["internals"], viewChanges);
        cut.Render(p => p.Add(x => x.Source, Sample).Add(x => x.FocusId, (string?)null)
            .Add(x => x.ViewId, "internals"));
        cut.WaitForAssertion(() =>
        {
            Assert.Equal(3, cut.FindAll("[data-flc4-node]").Count);
            Assert.NotNull(cut.Find("[data-flc4-node='orders']"));
        });

        await cut.InvokeAsync(() => cut.Instance.SetFlowAsync("checkout").AsTask());
        Assert.Equal(["checkout"], flowChanges);
    }

    [Fact]
    public void KeyboardBandsAndToolbarButtonsChangeTheDetailLevel()
    {
        var cut = Viewer(p => p.Add(x => x.ZoomLevels,
        [
            new LikeC4ZoomLevel("far", "Far", 0, MaxDepth: 0),
            new LikeC4ZoomLevel("near", "Near", 0.5, MaxDepth: 2),
            new LikeC4ZoomLevel("deep", "Deep", 1, ShowEdgeLabels: true)
        ]));

        Assert.Equal("0,0.5,1", cut.Find($".{Like4Css.Root}").GetAttribute("data-flc4-zoom-thresholds"));
        Assert.Equal("deep", cut.Find($".{Like4Css.Root}").GetAttribute("data-flc4-band"));
        Assert.NotNull(ButtonByText(cut, "Far"));
        Assert.NotNull(ButtonByText(cut, "Deep"));

        ButtonByText(cut, "Far").Click();
        cut.WaitForAssertion(() =>
            Assert.Equal("far", cut.Find($".{Like4Css.Root}").GetAttribute("data-flc4-band")));
        Assert.True(cut.Find("[data-flc4-node='orders.svc']").ClassList.Contains(Like4Css.LevelHidden));

        cut.Find($".{Like4Css.Viewport}").KeyDown(new KeyboardEventArgs { Key = "3" });
        cut.WaitForAssertion(() =>
            Assert.Equal("deep", cut.Find($".{Like4Css.Root}").GetAttribute("data-flc4-band")));
        Assert.All(cut.FindAll($"text.{Like4Css.EdgeLabel}"), label =>
            Assert.True(label.ClassList.Contains(Like4Css.EdgeLabelVisible)));

        ButtonByText(cut, "Near").Click();
        cut.WaitForAssertion(() =>
            Assert.Equal("near", cut.Find($".{Like4Css.Root}").GetAttribute("data-flc4-band")));
    }

    [Fact]
    public void DefaultOverviewBandHidesNestedNodesAndLabelsContainers()
    {
        var cut = Viewer();
        cut.Find($".{Like4Css.Viewport}").KeyDown(new KeyboardEventArgs { Key = "1" });
        cut.WaitForAssertion(() =>
            Assert.Equal("overview", cut.Find($".{Like4Css.Root}").GetAttribute("data-flc4-band")));

        Assert.True(cut.Find("[data-flc4-node='orders.api']").ClassList.Contains(Like4Css.LevelHidden));
        Assert.Contains(Like4Css.LevelCompact, cut.Find("[data-flc4-node='orders']").ClassList);
        Assert.NotNull(cut.Find($"[data-flc4-node='orders'] .{Like4Css.LevelLabel}"));
        Assert.NotNull(cut.Find($"[data-flc4-node='orders'] .{Like4Css.LevelLabelTitle}"));
    }

    [Fact]
    public void EmptyErrorAndVisibilityFlagsRenderAsConfigured()
    {
        var error = Render<FlareLikeC4>(p => p.Add(x => x.Source, "model { broken ="));
        var alert = error.Find("[role='alert']");
        Assert.Contains(LikeC4Strings.ParseError, alert.TextContent);

        var empty = Render<FlareLikeC4>(p => p
            .Add(x => x.AriaLabel, "Architecture")
            .Add(x => x.EmptyText, "Nothing here"));
        Assert.Equal("Architecture", empty.Find("[role='region']").GetAttribute("aria-label"));
        Assert.Equal("Nothing here", empty.Find($".{Like4Css.Empty}").TextContent);

        var cut = Viewer(p => p
            .Add(x => x.ShowToolbar, false)
            .Add(x => x.ShowLegend, false)
            .Add(x => x.ShowDetails, false));
        Assert.Empty(cut.FindAll($".{Like4Css.Toolbar}"));
        Assert.Empty(cut.FindAll($".{Like4Css.Legend}"));
        cut.Find("[data-flc4-node='orders.api'] [role='button']").Click();
        Assert.Empty(cut.FindAll($".{Like4Css.Panel}"));
    }

    [Fact]
    public async Task LiveLocalizationUpdatesToolbarTexts()
    {
        var culture = new FlareLocalization();
        culture.SetCulture(CultureInfo.GetCultureInfo("en-US"));
        Services.AddSingleton<IFlareLocalization>(culture);
        var cut = Render<FlareLocalizationProvider>(p => p.AddChildContent<FlareLikeC4>(viewer =>
        {
            viewer.Add(x => x.Source, Sample);
        }));
        var viewerComponent = cut.FindComponent<FlareLikeC4>();
        Assert.NotNull(ButtonByText(viewerComponent, "Overview"));

        await cut.InvokeAsync(() =>
            culture.SetCulture(CultureInfo.GetCultureInfo("de-DE"), CultureInfo.GetCultureInfo("ru")));

        cut.WaitForAssertion(() =>
        {
            var text = culture.GetLocalizer<LikeC4Strings>();
            var button = viewerComponent.FindAll("button")
                .First(candidate => candidate.TextContent.Trim() == text["LikeC4_Overview"].Value);
            Assert.NotNull(button);
        });
    }

    [Fact]
    public void StaticStringsFollowTheCurrentUiCulture()
    {
        using var ru = new LikeC4UiCulture("ru-RU");
        var cut = Viewer();
        Assert.NotNull(ButtonByText(cut, LikeC4Strings.Overview));
        Assert.Equal("\u041E\u0431\u0437\u043E\u0440", LikeC4Strings.Overview);
    }
}
