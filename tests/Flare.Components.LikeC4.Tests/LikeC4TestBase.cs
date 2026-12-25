using Bunit;
using Flare.Components.LikeC4;
using Flare.Components.Tests;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.LikeC4.Tests;

public abstract class LikeC4TestBase : FlareTestContext
{
    protected const string Sample = """
        specification {
          element system { notation 'External system' style { color secondary } }
          element database { notation 'Database' style { shape cylinder color green } }
          element service { notation 'Service' style { color primary size large } }
          element component { notation 'Component' style { color blue } }
          relationship http { notation 'HTTP' line solid color sky }
          relationship sql { notation 'SQL' line dashed color green }
          tag dead { color gray }
        }
        model {
          shop = system 'Web shop' { technology 'React' }
          db = database 'Orders database' { technology 'PostgreSQL' }
          orders = service 'order-service' {
            technology 'ASP.NET Core'
            summary 'Orders flow'
            description '''
              Takes orders from the shop.
              - One transaction per change
            '''
            api = component 'Order API' {
              summary 'POST /orders'
              metadata { source 'OrdersController.cs' }
            }
            svc = component 'Order service' { summary 'Lifecycle' }
            #dead
          }
          shop -[http]-> orders.api 'POST /orders' { #dead }
          orders.api -[sql]-> db 'save'
          orders.svc -[sql]-> db 'sync'
        }
        views {
          view index {
            title 'Overview'
            include *
          }
          view internals of orders {
            title 'Components'
            include *
          }
          dynamic view checkout {
            title 'Place an order'
            description 'Checkout flow'
            shop -> orders.api 'POST /orders' { notes '201 with id' }
            orders.api -> db 'Save the order'
          }
        }
        """;

    protected LikeC4TestBase() => Services.AddFlareLikeC4();

    protected IRenderedComponent<FlareLikeC4> Viewer(Action<ComponentParameterCollectionBuilder<FlareLikeC4>>? configure = null) =>
        Render<FlareLikeC4>(parameters =>
        {
            parameters.Add(x => x.Source, Sample);
            configure?.Invoke(parameters);
        });
}

internal sealed class LikeC4UiCulture : IDisposable
{
    private readonly System.Globalization.CultureInfo _previous;

    public LikeC4UiCulture(string name)
    {
        _previous = System.Globalization.CultureInfo.CurrentUICulture;
        System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(name);
    }

    public void Dispose() => System.Globalization.CultureInfo.CurrentUICulture = _previous;
}
