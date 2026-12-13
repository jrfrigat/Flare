using Flare.Icons;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components.Tests;

/// <summary>
/// An icon sits in every button, menu, tab and boolean cell, so its hot path must not allocate per
/// render: the render fragment is cached per descriptor and a style with nothing to say returns null
/// without building a list.
/// </summary>
public sealed class FlareIconAllocationTests
{
    private sealed record ProbeIcon : FlareIcon
    {
        protected override void Build(RenderTreeBuilder builder) { }
        public string ClassFor(string? modifier) => BuildClass(modifier);
        public string? StyleFor(string? extra) => BuildStyle(extra);
    }

    [Fact]
    public void Render_ReturnsTheSameFragment()
    {
        var icon = new ProbeIcon();
        Assert.Same(icon.Render(), icon.Render());
    }

    [Fact]
    public void Render_DoesNotAllocateAfterTheWarmUp()
    {
        var icon = new ProbeIcon();
        _ = icon.Render();
        var before = GC.GetAllocatedBytesForCurrentThread();

        for (var i = 0; i < 1000; i++) _ = icon.Render();

        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True(allocated < 1024, $"Render allocated {allocated} bytes over 1000 calls.");
    }

    [Fact]
    public void BuildStyle_WithoutParts_ReturnsNullAndDoesNotAllocate()
    {
        var icon = new ProbeIcon();
        Assert.Null(icon.StyleFor(null));
        var before = GC.GetAllocatedBytesForCurrentThread();

        for (var i = 0; i < 1000; i++) _ = icon.StyleFor(null);

        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True(allocated < 512, $"BuildStyle allocated {allocated} bytes over 1000 empty calls.");
    }

    [Fact]
    public void BuildClass_WithoutParts_ReturnsTheRootConstant()
    {
        var icon = new ProbeIcon();
        var root = icon.ClassFor(null);
        var before = GC.GetAllocatedBytesForCurrentThread();

        for (var i = 0; i < 1000; i++)
            Assert.Same(root, icon.ClassFor(null));

        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.True(allocated < 1024, $"BuildClass allocated {allocated} bytes over 1000 empty calls.");
    }
}
