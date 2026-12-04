using System.Reflection;
using Flare.Components;
using Microsoft.AspNetCore.Components;

namespace Flare.Guards.Tests;

/// <summary>
/// The grid has one default height contract and three public places can state it: the parameter, the
/// compatibility config and the resolver. A written literal in any of them would silently bring back
/// the 400px cap that the default fill replaced, so the default is asserted to stay unset.
/// </summary>
public class DataGridHeightDefaultTests
{
    [Fact]
    public void DataGrid_Height_HasNoWrittenDefault()
    {
        var closed = typeof(FlareDataGrid<>).MakeGenericType(typeof(object));
        var property = closed.GetProperty(nameof(FlareDataGrid<object>.Height));

        Assert.NotNull(property);
        Assert.NotNull(property!.GetCustomAttribute<ParameterAttribute>());
        Assert.Null(property.GetValue(Activator.CreateInstance(closed)));
    }

    [Fact]
    public void DataGridVirtualization_Height_HasNoWrittenDefault()
    {
        Assert.Null(new DataGridVirtualization().Height);
    }

    [Fact]
    public void Resolver_Height_DefaultsToUnset()
    {
        Assert.Null(DataGridConfigResolver.ResolveHeight(null, null));
    }
}
