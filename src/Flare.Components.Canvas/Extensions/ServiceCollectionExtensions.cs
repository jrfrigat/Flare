using Flare.Components.Canvas.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Flare.Components.Canvas;

/// <summary>DI registration for the Flare.Components.Canvas package.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the canvas grid package's services (the typed JS interop that attaches and drives the
    /// canvas renderer). Call this in addition to <c>AddFlare()</c> when using
    /// <see cref="FlareCanvasDataGrid{TItem}"/>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddFlareCanvas(this IServiceCollection services)
    {
        services.AddScoped<ICanvasDataGridJsService, CanvasDataGridJsService>();
        return services;
    }
}
