using Flare.Components.LikeC4;
using Flare.Components.LikeC4.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Flare.Components.LikeC4.Tests;

public sealed class LikeC4ServicesTests
{
    [Fact]
    public void AddFlareLikeC4RegistersTheTypedJsServiceAsScoped()
    {
        var services = new ServiceCollection();
        var returned = services.AddFlareLikeC4();

        Assert.Same(services, returned);
        var registration = Assert.Single(services, descriptor => descriptor.ServiceType == typeof(ILikeC4JsService));
        Assert.Equal(ServiceLifetime.Scoped, registration.Lifetime);
        Assert.Equal(typeof(LikeC4JsService), registration.ImplementationType);
    }
}
