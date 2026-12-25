using System.Globalization;
using System.Text.RegularExpressions;
using Flare.Components.LikeC4.Services;
using Flare.Css.Classes;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Flare.Components.LikeC4.Tests;

public sealed class LikeC4DragTests : LikeC4TestBase
{
    private sealed class FakeLikeC4View : ILikeC4JsView
    {
        public (double X, double Y)? Delta { get; set; }

        public ValueTask FitAsync() => ValueTask.CompletedTask;

        public ValueTask StepZoomAsync(int direction) => ValueTask.CompletedTask;

        public ValueTask RevealAsync(string elementId) => ValueTask.CompletedTask;

        public ValueTask FocusAsync(string elementId) => ValueTask.CompletedTask;

        public ValueTask SetBandAsync(double targetZoom) => ValueTask.CompletedTask;

        public ValueTask<(double X, double Y)?> DragDeltaAsync(double clientX, double clientY) =>
            ValueTask.FromResult(Delta);

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class FakeLikeC4Service(FakeLikeC4View view) : ILikeC4JsService
    {
        public bool Attached { get; private set; }

        public ValueTask<ILikeC4JsView?> AttachAsync(
            ElementReference root,
            DotNetObjectReference<FlareLikeC4> dotNetReference)
        {
            Attached = true;
            return ValueTask.FromResult<ILikeC4JsView?>(view);
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private readonly record struct Box(double X, double Y, double Width, double Height);

    private (IRenderedComponent<FlareLikeC4> Cut, FakeLikeC4View View) RenderWithFake()
    {
        var view = new FakeLikeC4View();
        var service = new FakeLikeC4Service(view);
        Services.AddSingleton<ILikeC4JsService>(service);
        var cut = Viewer();
        cut.WaitForAssertion(() => Assert.True(service.Attached));
        return (cut, view);
    }

    private static Box BoxOf(IRenderedComponent<FlareLikeC4> cut, string id)
    {
        var style = cut.Find($"[data-flc4-node='{id}']").GetAttribute("style") ?? string.Empty;
        return new Box(
            Read(style, "left"),
            Read(style, "top"),
            Read(style, "width"),
            Read(style, "height"));
    }

    private static double Read(string style, string name)
    {
        var match = Regex.Match(style, name + @":(-?[0-9.]+)px");
        Assert.True(match.Success, $"missing {name} in '{style}'");
        return double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
    }

    private static async Task DropAsync(IRenderedComponent<FlareLikeC4> cut, string nodeId)
    {
        var context = cut.FindComponent<FlareDragContext<LikeC4NodeDragPayload>>();
        var target = cut.Find("[data-flc4-scene]").GetAttribute("data-flare-drop")!;
        await cut.InvokeAsync(() => context.Instance.OnDropAsync(nodeId, target, -1, "into", null, 120, 80));
    }

    [Fact]
    public void NodesExposeFlareDragAttributesAndSharedGroup()
    {
        var cut = Viewer();

        var container = cut.Find("[data-flc4-node='orders']");
        Assert.Equal("orders", container.GetAttribute("data-flare-drag"));
        var group = container.GetAttribute("data-flare-drag-group");
        Assert.False(string.IsNullOrWhiteSpace(group));
        var handle = $"[data-{Drag.Handle}]";
        Assert.NotNull(container.QuerySelector(handle));
        Assert.NotNull(cut.Find("[data-flc4-node='orders.api']").QuerySelector(handle));

        var scene = cut.Find("[data-flc4-scene]");
        Assert.Equal(group, scene.GetAttribute("data-flare-drag-group"));
        Assert.Equal("into", scene.GetAttribute("data-flare-drop-placement"));
        Assert.NotNull(scene.GetAttribute("data-flare-drop"));
        var context = cut.Find($".{Drag.Context}");
        Assert.Equal(group, context.GetAttribute("data-flare-drag-context-group"));
        Assert.Null(context.GetAttribute("data-flare-drag-keyboard"));
    }

    [Fact]
    public async Task DraggingARootNodeMovesItAndExpandsTheScene()
    {
        var (cut, view) = RenderWithFake();
        var before = BoxOf(cut, "shop");
        var sceneBefore = cut.Find("[data-flc4-scene]").GetAttribute("style") ?? string.Empty;
        var edgeBefore = cut.Find("path[data-flc4-edge]").GetAttribute("d");
        view.Delta = (5000, 4000);

        await DropAsync(cut, "shop");

        cut.WaitForAssertion(() =>
        {
            var moved = BoxOf(cut, "shop");
            Assert.Equal(before.X + 5000, moved.X, 2);
            Assert.Equal(before.Y + 4000, moved.Y, 2);
        });
        var sceneAfter = cut.Find("[data-flc4-scene]").GetAttribute("style") ?? string.Empty;
        Assert.True(Read(sceneAfter, "width") > Read(sceneBefore, "width"));
        Assert.True(Read(sceneAfter, "height") > Read(sceneBefore, "height"));
        Assert.NotEqual(edgeBefore, cut.Find("path[data-flc4-edge]").GetAttribute("d"));
    }

    [Fact]
    public async Task DraggingAContainerMovesContentsAndLeavesClampInsideTheParent()
    {
        var (cut, view) = RenderWithFake();
        var ordersBefore = BoxOf(cut, "orders");
        var apiBefore = BoxOf(cut, "orders.api");
        view.Delta = (21, 13);

        await DropAsync(cut, "orders");

        cut.WaitForAssertion(() =>
        {
            var orders = BoxOf(cut, "orders");
            var api = BoxOf(cut, "orders.api");
            Assert.Equal(ordersBefore.X + 21, orders.X, 2);
            Assert.Equal(ordersBefore.Y + 13, orders.Y, 2);
            Assert.Equal(apiBefore.X + 21, api.X, 2);
            Assert.Equal(apiBefore.Y + 13, api.Y, 2);
        });

        view.Delta = (10000, 10000);
        await DropAsync(cut, "orders.api");
        cut.WaitForAssertion(() =>
        {
            var orders = BoxOf(cut, "orders");
            var api = BoxOf(cut, "orders.api");
            Assert.True(api.X >= orders.X - 0.01);
            Assert.True(api.Y >= orders.Y - 0.01);
            Assert.True(api.X + api.Width <= orders.X + orders.Width + 0.01);
            Assert.True(api.Y + api.Height <= orders.Y + orders.Height + 0.01);
        });
    }

    [Fact]
    public async Task PositionsSurviveViewSwitchAndResetWithTheModel()
    {
        var (cut, view) = RenderWithFake();
        var before = BoxOf(cut, "orders");
        view.Delta = (17, 11);

        await DropAsync(cut, "orders");
        cut.WaitForAssertion(() => Assert.Equal(before.X + 17, BoxOf(cut, "orders").X, 2));

        await cut.InvokeAsync(() => cut.Instance.SetViewAsync("internals").AsTask());
        cut.WaitForAssertion(() =>
        {
            var moved = BoxOf(cut, "orders");
            Assert.Equal(before.X + 17, moved.X, 2);
            Assert.Equal(before.Y + 11, moved.Y, 2);
        });

        cut.Render(p => p.Add(x => x.Source, Sample + "\n// changed model source"));
        cut.WaitForAssertion(() => Assert.NotEqual(before.X + 17, BoxOf(cut, "orders").X, 2));
    }

    [Fact]
    public async Task ARefusedOrUnknownDropDoesNotMoveNodes()
    {
        var (cut, _) = RenderWithFake();
        var before = BoxOf(cut, "orders");

        await DropAsync(cut, "missing");

        Assert.Equal(before, BoxOf(cut, "orders"));
    }
}
