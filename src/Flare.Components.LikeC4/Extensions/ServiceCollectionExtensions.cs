using Flare.Components.LikeC4.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Flare.Components.LikeC4;

/// <summary>DI registration for the Flare.Components.LikeC4 package.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the LikeC4 viewer services (typed JS interop for pan, zoom and fit). Call this in addition to
    /// <c>AddFlare()</c> when using <see cref="FlareLikeC4"/>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddFlareLikeC4(this IServiceCollection services)
    {
        services.AddScoped<ILikeC4JsService, LikeC4JsService>();
        return services;
    }
}
