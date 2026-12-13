namespace Flare.Components.Tests;

/// <summary>
/// A submenu trigger sits in every menu entry that opens one, and its class is rebuilt on each
/// render. The plain trigger - enabled and not focused - must return the ready string without
/// allocating an array, a Where iterator or a joined copy.
/// </summary>
public sealed class FlareSubMenuClassAllocationTests : FlareTestContext
{
    private static string Plain =>
        $"{Css.Classes.Menu.Item} {Css.Classes.Menu.SubmenuActivator}";

    [Fact]
    public void PlainTrigger_DoesNotAllocate()
    {
        var activator = Render<FlareSubMenu>().Instance;
        Assert.Equal(Plain, activator._activatorClass);

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 1000; i++) _ = activator._activatorClass;
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.True(allocated < 512, $"The activator class allocated {allocated} bytes over 1000 plain calls.");
    }

    [Fact]
    public void DisabledTrigger_KeepsTheClassOrder()
    {
        var activator = Render<FlareSubMenu>(p => p.Add(x => x.Disabled, true)).Instance;
        Assert.Equal($"{Plain} {Css.Classes.Menu.ItemDisabled}", activator._activatorClass);
    }
}
