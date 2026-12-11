using System.Reflection;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class FlareSizeGuardTests
{
    // Components whose Size adoption lands in TASK-1241..TASK-1243. Entries are removed together with
    // those tasks; an empty set means every sized component uses the shared context.
    private static readonly HashSet<string> Pending = new(StringComparer.Ordinal)
    {
        "Flare.Components.DataGridFilterInput",
        "Flare.Components.FlareAvatar",
        "Flare.Components.FlareAvatarGroup",
        "Flare.Components.FlareBadge",
        "Flare.Components.FlareCheckbox",
        "Flare.Components.FlareChip",
        "Flare.Components.FlareClipboard",
        "Flare.Components.FlareColorPicker",
        "Flare.Components.FlareDataGridFilterPresets",
        "Flare.Components.FlareDataGridPager",
        "Flare.Components.FlareDataGridQuickFilter",
        "Flare.Components.FlareDateRangePicker",
        "Flare.Components.FlareFieldBase",
        "Flare.Components.FlareFieldChrome",
        "Flare.Components.FlareFileUploadButton",
        "Flare.Components.FlareIconButton",
        "Flare.Components.FlareMenuButton",
        "Flare.Components.FlareMeter",
        "Flare.Components.FlarePagination",
        "Flare.Components.FlareProgressBase",
        "Flare.Components.FlareRating",
        "Flare.Components.FlareSlider",
        "Flare.Components.FlareSplitButton",
        "Flare.Components.FlareStat",
        "Flare.Components.FlareSwitch",
    };

    [Fact]
    public void EverySizedComponent_ImplementsIFlareSized()
    {
        var declarers = typeof(FlareButton).Assembly.GetTypes()
            .Where(t => t.IsPublic && !t.IsInterface && !t.IsEnum && !t.IsGenericTypeDefinition)
            .Select(t => t.GetProperty("Size", BindingFlags.Public | BindingFlags.Instance))
            .Where(p => p?.PropertyType == typeof(FlareSize))
            .Select(p => p!.DeclaringType!)
            .Distinct();

        var missing = declarers
            .Where(t => !typeof(IFlareSized).IsAssignableFrom(t) && !Pending.Contains(t.FullName!))
            .Select(t => t.FullName)
            .ToArray();

        Assert.Empty(missing);
    }

    [Fact]
    public void EverySizedComponent_DeclaresSizeContextCascade()
    {
        var types = typeof(FlareButton).Assembly.GetTypes()
            .Where(t => t.IsPublic && !t.IsAbstract && typeof(IFlareSized).IsAssignableFrom(t))
            .ToArray();

        var missing = types
            .Where(t => !DeclaresSizeContext(t))
            .Select(t => t.FullName)
            .ToArray();

        Assert.Empty(missing);
    }

    private static bool DeclaresSizeContext(Type type)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            foreach (var property in current.GetProperties(
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            {
                if (property.GetCustomAttribute<CascadingParameterAttribute>() is not null
                    && property.PropertyType == typeof(IFlareSizeContext))
                    return true;
            }
        }

        return false;
    }
}
