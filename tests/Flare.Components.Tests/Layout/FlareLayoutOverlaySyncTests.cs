using Flare.Abstractions;
using Flare.Components;
using Flare.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Flare.Components.Tests;

// The layout syncs the floating drawers into the top layer from OnAfterRenderAsync, awaiting JS
// interop between each raise/drop. A second render must not enter that sync while the first one is
// still awaiting: the shared lists would be mutated twice and closing a mobile drawer from Escape
// threw ArgumentOutOfRangeException from the raised-drawer list indexer.
public sealed class FlareLayoutOverlaySyncTests : FlareTestContext
{
    private readonly GatedOverlayRuntime _runtime;
    private readonly BrowserViewportService _viewport;

    public FlareLayoutOverlaySyncTests()
    {
        _runtime = new GatedOverlayRuntime(JSInterop.JSRuntime);
        _viewport = new BrowserViewportService(_runtime);
        Services.AddScoped<IBrowserViewportService>(_ => _viewport);
        Services.AddScoped<IOverlayJsService>(_ => new OverlayJsService(_runtime));
    }

    private static RenderFragment Content(bool open) => builder =>
    {
        builder.OpenComponent<FlareLayoutDrawer>(0);
        builder.AddAttribute(1, nameof(FlareLayoutDrawer.Variant), DrawerVariant.Responsive);
        builder.AddAttribute(2, nameof(FlareLayoutDrawer.Open), open);
        builder.AddAttribute(3, nameof(FlareLayoutDrawer.Width), "16rem");
        builder.CloseComponent();
    };

    [Fact]
    public async Task ClosingMobileDrawerFromEscape_WhileRaiseIsInFlight_DropsTheLeakedTopLayer()
    {
        var cut = Render<FlareLayout>(p => p
            .Add(x => x.Responsive, true)
            .Add(x => x.ChildContent, Content(open: false)));
        await _viewport.OnViewportResized(390, 844);
        var drawer = cut.FindComponents<FlareLayoutDrawer>().Single();

        _runtime.Defer("raiseToTopLayer");
        await cut.InvokeAsync(() => drawer.Instance.ToggleAsync());
        cut.WaitForAssertion(() => Assert.Equal(1, _runtime.DeferredCount), TimeSpan.FromSeconds(5));
        Assert.True(drawer.Instance.IsOpen);

        // Escape closes the drawer while the raise of the shared scrim is still awaiting interop.
        await cut.InvokeAsync(() => drawer.Instance.CloseFromEsc());
        Assert.False(drawer.Instance.IsOpen);

        _runtime.Defer("dropFromTopLayer");
        _runtime.ReleaseAll();
        cut.WaitForAssertion(() => Assert.Equal(1, _runtime.DeferredCount), TimeSpan.FromSeconds(5));
        _runtime.ReleaseAll();
        // The in-flight raise raised the scrim and the drawer for the now-closed overlay; the queued
        // pass drops the drawer and the scrim instead of leaving them in the top layer.
        cut.WaitForAssertion(() => Assert.Equal(2, _runtime.Count("dropFromTopLayer")), TimeSpan.FromSeconds(5));
        Assert.Empty(cut.FindAll($".{Css.Classes.Layout.DrawerOpenMod}"));
    }

    // Delays the overlay module's raise/drop calls until the test releases them, so a render while
    // the top-layer sync is awaiting interop is deterministic instead of timing-dependent.
    private sealed class GatedOverlayRuntime(IJSRuntime runtime) : IJSRuntime
    {
        private readonly List<string> _calls = [];
        private readonly List<TaskCompletionSource> _deferred = [];
        private string? _deferIdentifier;

        public int DeferredCount => _deferred.Count;

        public int Count(string identifier) => _calls.Count(call => call == identifier);

        public void Defer(string identifier) => _deferIdentifier = identifier;

        public void ReleaseAll()
        {
            foreach (var gate in _deferred.ToArray()) gate.TrySetResult();
            _deferred.Clear();
        }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => InvokeAsync<TValue>(identifier, default, args);

        public async ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            if (typeof(TValue) != typeof(IJSObjectReference))
                return await runtime.InvokeAsync<TValue>(identifier, cancellationToken, args);

            var reference = await runtime.InvokeAsync<IJSObjectReference>("import", cancellationToken, args);
            return (TValue)(object)new GatedReference(reference, this);
        }

        private sealed class GatedReference(IJSObjectReference inner, GatedOverlayRuntime owner) : IJSObjectReference
        {
            public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
                => InvokeAsync<TValue>(identifier, default, args);

            public async ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            {
                owner._calls.Add(identifier);
                if (owner._deferIdentifier == identifier)
                {
                    var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                    owner._deferred.Add(gate);
                    await gate.Task;
                }
                return await inner.InvokeAsync<TValue>(identifier, cancellationToken, args);
            }

            public ValueTask DisposeAsync() => inner.DisposeAsync();
        }
    }
}
