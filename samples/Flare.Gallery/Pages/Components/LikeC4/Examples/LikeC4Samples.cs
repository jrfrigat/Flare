namespace Flare.Gallery.Pages.Components.LikeC4.Examples;

/// <summary>LikeC4 DSL sources the LikeC4 demos share.</summary>
public static class LikeC4Samples
{
    /// <summary>A small shop architecture with two views, tags, metadata and a checkout flow.</summary>
    public const string Shop = """
        specification {
          element actor { notation 'Actor' style { color secondary } }
          element system { notation 'System' style { color primary } }
          element service { notation 'Service' style { color primary size large } }
          element database { notation 'Database' style { shape cylinder color green } }
          element queue { notation 'Queue' style { shape queue color warning } }
          relationship http { notation 'HTTP' line solid color sky }
          relationship sql { notation 'SQL' line dashed color green }
          relationship publishes { notation 'Publishes' line dotted color warning }
          tag deprecated { color gray }
        }
        model {
          customer = actor 'Customer' { summary 'Places orders' }
          shop = system 'Web shop' {
            technology 'Blazor'
            summary 'Storefront'
            api = service 'Order API' {
              technology 'ASP.NET Core'
              summary 'POST /orders'
              metadata { owner 'Orders team' }
            }
            web = service 'Storefront UI' { summary 'Cart and checkout' }
            #deprecated
          }
          db = database 'Orders DB' { technology 'PostgreSQL' }
          events = queue 'Order events' { technology 'Kafka' }
          customer -[http]-> shop.web 'Browses'
          shop.web -[http]-> shop.api 'POST /orders'
          shop.api -[sql]-> db 'Saves orders'
          shop.api -[publishes]-> events 'Order placed'
        }
        views {
          view index {
            title 'System context'
            include *
          }
          view internals of shop {
            title 'Web shop internals'
            include *
          }
          dynamic view checkout {
            title 'Place an order'
            description 'Happy path from the browser to the queue'
            customer -> shop.web 'Checkout'
            shop.web -> shop.api 'POST /orders'
            shop.api -> db 'Insert' { notes 'One transaction' }
            shop.api -> events 'Publish'
          }
        }
        """;
}
