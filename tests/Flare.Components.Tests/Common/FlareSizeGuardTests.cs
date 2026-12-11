using System.Reflection;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class FlareSizeGuardTests
{
    // The DataGrid chrome components are adopted with the grid itself in TASK-1247. An empty set means
    // every sized component uses the shared context.
    private static readonly HashSet<string> Pending = new(StringComparer.Ordinal)
    {
        "Flare.Components.DataGridFilterInput",
        "Flare.Components.FlareDataGridFilterPresets",
        "Flare.Components.FlareDataGridPager",
        "Flare.Components.FlareDataGridQuickFilter",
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
