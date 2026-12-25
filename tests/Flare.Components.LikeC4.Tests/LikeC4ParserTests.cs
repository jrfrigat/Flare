using Flare.Components.LikeC4;

namespace Flare.Components.LikeC4.Tests;

public sealed class LikeC4ParserTests
{
    private const string Sample = """
        specification {
          element service { notation 'Our service' style { color primary size large } }
          element database { notation 'Database' style { shape cylinder color green } }
          element system { notation 'External system' style { color secondary } }
          relationship http { notation 'HTTP' line solid color sky }
          relationship sql { notation 'SQL' line dashed color green }
          tag dead { color gray }
            tag authenticated { color red }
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
          shop -[http]-> orders.api 'POST /orders' {
            #authenticated
          }
          orders.api -[sql]-> db 'JPA'
          orders.svc -[sql]-> db 'sync'
        }

        views {
          view index {
            title 'Overview'
            include *
            autoLayout LeftRight
          }
          view internals of orders {
            title 'Components'
            include *
          }
          dynamic view placeOrder {
            title 'Place an order'
            description 'Checkout flow'
            shop -> orders.api 'POST /orders' { notes '201 with id' }
            orders.api -> db 'Save the order'
          }
        }
        """;

    [Fact]
    public void ParsesSpecificationModelViewsAndFlows()
    {
        var model = LikeC4Parser.Parse(Sample);

        Assert.Equal(3, model.Specification.Elements.Count);
        Assert.Equal(2, model.Specification.Relationships.Count);
        Assert.Equal(2, model.Specification.Tags.Count);
        Assert.Equal("Our service", model.Specification.Elements[0].Title);
        Assert.Equal("cylinder", model.Specification.Elements[1].Style?.Shape);
        Assert.Equal("HTTP", model.Specification.Relationships[0].Title);
        Assert.Equal(3, model.Elements.Count);

        var orders = model.FindElement("orders");
        Assert.NotNull(orders);
        Assert.Equal("order-service", orders.Title);
        Assert.Equal("ASP.NET Core", orders.Technology);
        Assert.Equal("Orders flow", orders.Summary);
        Assert.Contains("One transaction per change", orders.Description);
        Assert.Contains("dead", orders.Tags);
        Assert.Equal(2, orders.Children.Count);

        var api = model.FindElement("orders.api");
        Assert.NotNull(api);
        Assert.Equal("POST /orders", api.Summary);
        Assert.Equal("OrdersController.cs", api.Metadata["source"]);

        Assert.Equal(3, model.Relationships.Count);
        var http = model.Relationships[0];
        Assert.Equal(("shop", "orders.api", "http", "POST /orders"), (http.From, http.To, http.Kind, http.Label));
        Assert.Contains("authenticated", http.Tags);

        Assert.Equal(2, model.Views.Count);
        Assert.Null(model.Views[0].Of);
        Assert.Equal("orders", model.Views[1].Of);
        Assert.Single(api.Metadata);
    }

    [Fact]
    public void ParsesDynamicViewStepsWithNotesAndDirections()
    {
        var model = LikeC4Parser.Parse(Sample);

        var flow = Assert.Single(model.DynamicViews);
        Assert.Equal("placeOrder", flow.Id);
        Assert.Equal("Place an order", flow.Title);
        Assert.Equal(2, flow.Steps.Count);
        Assert.Equal(("shop", "orders.api", "POST /orders", "201 with id"),
            (flow.Steps[0].From, flow.Steps[0].To, flow.Steps[0].Label, flow.Steps[0].Notes));
        Assert.Equal(("orders.api", "db", "Save the order", null),
            (flow.Steps[1].From, flow.Steps[1].To, flow.Steps[1].Label, flow.Steps[1].Notes));
    }

    [Fact]
    public void ReverseStepFlipsDirection()
    {
        var model = LikeC4Parser.Parse("""
            model {
              a = service 'A' { }
              b = service 'B' { }
            }
            views {
              dynamic view flow {
                a <- b 'returns'
              }
            }
            """);

        var step = Assert.Single(Assert.Single(model.DynamicViews).Steps);
        Assert.Equal(("b", "a", "returns"), (step.From, step.To, step.Label));
    }

    [Fact]
    public void TryParseReportsMalformedSource()
    {
        Assert.False(LikeC4Parser.TryParse("model { broken =", out var model, out var error));
        Assert.Null(model);
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Fact]
    public void GallerySampleParsesWithViewsFlowsTagsAndMetadata()
    {
        const string shop = """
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

        var model = LikeC4Parser.Parse(shop);

        Assert.Equal(5, model.Specification.Elements.Count);
        Assert.Equal(3, model.Specification.Relationships.Count);
        Assert.Single(model.Specification.Tags);
        Assert.Equal(4, model.Relationships.Count);
        Assert.Equal("Orders team", model.FindElement("shop.api")!.Metadata["owner"]);
        Assert.Contains("deprecated", model.FindElement("shop")!.Tags);
        Assert.Equal(2, model.Views.Count);
        Assert.Equal("shop", model.Views[1].Of);
        Assert.Equal(4, Assert.Single(model.DynamicViews).Steps.Count);
        Assert.Equal("One transaction", model.DynamicViews[0].Steps[2].Notes);
    }
}
