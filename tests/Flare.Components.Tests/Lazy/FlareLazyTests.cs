using Flare.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.JSInterop;

namespace Flare.Components.Tests;

// FlareLazy in static SSR has no IntersectionObserver to wait for, so it must render its content
// rather than the placeholder. In an interactive renderer it keeps the placeholder until the
// observer reports the element visible.
public sealed class FlareLazyTests : FlareTestContext
{
    private sealed class StubLazyJsService : ILazyJsService
    {
        public ValueTask InitAsync<T>(ElementReference element, DotNetObjectReference<T> dotNetRef,
            string rootMargin, bool keepRendered, string? rootSelector) where T : class => ValueTask.CompletedTask;

        public ValueTask RemoveAsync(ElementReference element) => ValueTask.CompletedTask;
    }

    private static RenderFragment Text(string value) => b => b.AddContent(0, value);

#if NET9_0_OR_GREATER
    [Fact]
    public async Task StaticSsr_RendersChildContentImmediatelyAndSkipsThePlaceholder()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ILazyJsService>(new StubLazyJsService());
        using var provider = services.BuildServiceProvider();
        await using var renderer = new HtmlRenderer(provider, NullLoggerFactory.Instance);
        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var output = await renderer.RenderComponentAsync<FlareLazy>(ParameterView.FromDictionary(
                new Dictionary<string, object?>
                {
                    ["MinHeight"] = "84px",
                    ["PlaceholderContent"] = Text("PLACEHOLDER"),
                    ["ChildContent"] = Text("REAL-CONTENT"),
                }));
            return output.ToHtmlString();
        });

        Assert.Contains("REAL-CONTENT", html);
        Assert.DoesNotContain("PLACEHOLDER", html);
        Assert.DoesNotContain("min-height", html);
    }
#endif

    [Fact]
    public void Interactive_ShowsThePlaceholderUntilTheObserverRevealsTheContent()
    {
#if NET9_0_OR_GREATER
        SetRendererInfo(new RendererInfo("Server", true));
#endif
        var cut = Render<FlareLazy>(p => p
            .Add(x => x.PlaceholderContent, Text("PLACEHOLDER"))
            .Add(x => x.ChildContent, Text("REAL-CONTENT")));

        Assert.Contains("PLACEHOLDER", cut.Markup);
        Assert.DoesNotContain("REAL-CONTENT", cut.Markup);

        cut.InvokeAsync(() => cut.Instance.OnVisibilityChanged(true));

        cut.WaitForAssertion(() => Assert.Contains("REAL-CONTENT", cut.Markup));
    }
}
