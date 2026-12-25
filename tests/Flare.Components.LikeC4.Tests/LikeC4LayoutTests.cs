using System.Reflection;
using Flare.Components.LikeC4;
using Flare.Css;

namespace Flare.Components.LikeC4.Tests;

public sealed class LikeC4LayoutTests
{
    private const string Source = """
        specification {
          element system { style { color secondary } }
          element database { style { shape cylinder color green } }
          element service { style { color primary size large } }
          element component { style { color blue } }
          relationship http { line solid color sky }
          relationship sql { line dashed color green }
        }
        model {
          shop = system 'Web shop' { }
          db = database 'Orders database' { }
          orders = service 'order-service' {
            api = component 'Order API' { }
            svc = component 'Order service' { }
          }
          shop -[http]-> orders.api 'POST /orders'
          orders.api -[sql]-> db 'save'
          orders.svc -[sql]-> db 'sync'
        }
        views {
          view index { include * }
          view internals of orders { include * }
          dynamic view checkout {
            shop -> orders.api 'POST /orders'
            orders.api -> db 'save'
          }
        }
        """;

    [Fact]
    public void LayoutContainsNestedNodesEdgesAndLegend()
    {
        var model = LikeC4Parser.Parse(Source);
        var scene = new LikeC4LayoutEngine().Build(model, model.Views[0], model.DynamicViews[0]);

        Assert.Equal(5, scene.Nodes.Count);
        var orders = Assert.Single(scene.Nodes, node => node.Id == "orders");
        var api = Assert.Single(scene.Nodes, node => node.Id == "orders.api");
        Assert.True(orders.IsContainer);
        Assert.Equal(0, orders.Depth);
        Assert.Equal(1, api.Depth);
        Assert.Equal("orders", api.ParentId);
        Assert.InRange(api.X, orders.X, orders.X + orders.Width);
        Assert.InRange(api.Y, orders.Y, orders.Y + orders.Height);
        Assert.All(scene.Nodes, node =>
        {
            Assert.True(node.Width > 0 && node.Height > 0);
            Assert.InRange(node.X, 0, scene.Width - node.Width);
            Assert.InRange(node.Y, 0, scene.Height - node.Height);
        });

        Assert.Equal(2, scene.Edges.Count(edge => edge.IsFlowStep));
        Assert.All(scene.Edges.Where(edge => edge.IsFlowStep), edge => Assert.False(string.IsNullOrWhiteSpace(edge.Path)));
        Assert.Contains(scene.Legend, entry => entry.IsElement && entry.Kind == "service");
        Assert.Contains(scene.Legend, entry => !entry.IsElement && entry.Kind == "sql" && entry.Line == "dashed");
    }

    [Fact]
    public void ManualPositionsMoveSubtreesAndExpandTheScene()
    {
        var model = LikeC4Parser.Parse(Source);
        var layout = new LikeC4LayoutEngine();
        var baseline = layout.Build(model, model.Views[0], null);
        var orders = baseline.Nodes.Single(node => node.Id == "orders");
        var api = baseline.Nodes.Single(node => node.Id == "orders.api");
        var ordersEdge = baseline.Edges.First(edge => edge.FromId == "orders.api" && edge.ToId == "db");
        var positions = new Dictionary<string, (double X, double Y)>
        {
            ["orders"] = (orders.X + 60, orders.Y + 30),
            ["orders.api"] = (api.X + 60, api.Y + 30),
            ["db"] = (baseline.Width, baseline.Height - 10)
        };

        var moved = layout.Build(model, model.Views[0], null, positions: positions);

        var movedOrders = moved.Nodes.Single(node => node.Id == "orders");
        var movedApi = moved.Nodes.Single(node => node.Id == "orders.api");
        Assert.Equal(orders.X + 60, movedOrders.X, 2);
        Assert.Equal(orders.Y + 30, movedOrders.Y, 2);
        Assert.Equal(api.X + 60, movedApi.X, 2);
        Assert.Equal(api.Y + 30, movedApi.Y, 2);
        var movedDb = moved.Nodes.Single(node => node.Id == "db");
        Assert.Equal(baseline.Width, movedDb.X, 2);
        Assert.Equal(baseline.Height - 10, movedDb.Y, 2);
        Assert.True(moved.Width > baseline.Width);
        Assert.True(moved.Height > baseline.Height);
        Assert.NotEqual(ordersEdge.Path, moved.Edges.First(edge => edge.FromId == "orders.api" && edge.ToId == "db").Path);

        var focused = layout.Build(model, model.Views[0], null, focusId: "orders.api", positions: positions);
        var focusedApi = focused.Nodes.Single(node => node.Id == "orders.api");
        Assert.Equal(api.X + 60, focusedApi.X, 2);
        Assert.Equal(api.Y + 30, focusedApi.Y, 2);
    }

    [Fact]
    public void ScopedViewShowsOnlyTheContainerSubtree()
    {
        var model = LikeC4Parser.Parse(Source);
        var scene = new LikeC4LayoutEngine().Build(model, model.Views[1], null);

        Assert.Equal(3, scene.Nodes.Count);
        Assert.Contains(scene.Nodes, node => node.Id == "orders");
        Assert.Contains(scene.Nodes, node => node.Id == "orders.api");
        Assert.Contains(scene.Nodes, node => node.Id == "orders.svc");
        Assert.DoesNotContain(scene.Nodes, node => node.Id == "shop");
        Assert.All(scene.Nodes, node => Assert.Equal(node.Id == "orders" ? 0 : 1, node.Depth));
    }

    [Fact]
    public void DynamicViewHighlightsStepsWithLabels()
    {
        var model = LikeC4Parser.Parse(Source);
        var flow = model.DynamicViews[0];
        var scene = new LikeC4LayoutEngine().Build(model, null, flow);

        var steps = scene.Edges.Where(edge => edge.IsFlowStep).ToArray();
        Assert.Equal(2, steps.Length);
        Assert.Equal(0, steps[0].StepIndex);
        Assert.Equal("POST /orders", steps[0].Label);
        Assert.Equal("shop", steps[0].FromId);
        Assert.Equal("orders.api", steps[0].ToId);
        Assert.Contains(scene.Edges, edge => !edge.IsFlowStep);
    }

    [Fact]
    public void FocusedProjectionShowsOnlyElementAndItsNeighbours()
    {
        var model = LikeC4Parser.Parse(Source);
        var scene = new LikeC4LayoutEngine().Build(model, null, null, "orders.api");

        Assert.Equal("orders.api", scene.FocusId);
        Assert.Equal(3, scene.Nodes.Count);
        Assert.Contains(scene.Nodes, node => node.Id == "orders.api");
        Assert.Contains(scene.Nodes, node => node.Id == "shop");
        Assert.Contains(scene.Nodes, node => node.Id == "db");
        Assert.DoesNotContain(scene.Nodes, node => node.Id == "orders.svc");
        Assert.Equal(2, scene.Edges.Count);
        Assert.All(scene.Edges, edge =>
            Assert.True(edge.FromId == "orders.api" || edge.ToId == "orders.api"));
        Assert.All(scene.Nodes, node => Assert.Equal(0, node.Depth));
    }

    [Fact]
    public void TagViewSelectsTaggedElementsAndKeepsContainers()
    {
        const string tagSource = """
            specification {
              element database
              element schema
              element table
              element procedure
            }
            model {
              db = database 'DB' {
                s = schema 'dbo' {
                  t = table 'Orders' { #table }
                  p = procedure 'usp_Sync' { #procedure }
                }
              }
            }
            views {
              view tables { include #table }
              view procedures { include #procedure }
            }
            """;
        var model = LikeC4Parser.Parse(tagSource);
        var tables = new LikeC4LayoutEngine().Build(
            model,
            model.Views.Single(view => view.Id == "tables"),
            null);
        Assert.Contains(tables.Nodes, node => node.Id == "db");
        Assert.Contains(tables.Nodes, node => node.Id == "db.s");
        Assert.Contains(tables.Nodes, node => node.Id == "db.s.t");
        Assert.DoesNotContain(tables.Nodes, node => node.Id == "db.s.p");

        var procedures = new LikeC4LayoutEngine().Build(
            model,
            model.Views.Single(view => view.Id == "procedures"),
            null);
        Assert.Contains(procedures.Nodes, node => node.Id == "db.s.p");
        Assert.DoesNotContain(procedures.Nodes, node => node.Id == "db.s.t");
    }

    [Fact]
    public void ContainerLevelAggregatesEdgesBetweenVisibleContainers()
    {
        var model = LikeC4Parser.Parse(Source);

        var roots = new LikeC4LayoutEngine().Build(
            model,
            model.Views[0],
            null,
            focusId: null,
            maxDepth: 0);
        Assert.Equal(2, roots.Edges.Count);
        Assert.Contains(roots.Edges, edge => edge.FromId == "shop" && edge.ToId == "orders" && edge.Kind == "http");
        var toDatabase = Assert.Single(roots.Edges, edge => edge.FromId == "orders" && edge.ToId == "db" && edge.Kind == "sql");
        Assert.Equal("sql \u00D72", toDatabase.Label);

        var components = new LikeC4LayoutEngine().Build(
            model,
            model.Views[0],
            null,
            focusId: null,
            maxDepth: 1);
        Assert.Equal(3, components.Edges.Count);
        Assert.Contains(components.Edges, edge => edge.FromId == "orders.api" && edge.ToId == "db");
        Assert.Contains(components.Edges, edge => edge.FromId == "orders.svc" && edge.ToId == "db");
    }

    [Fact]
    public void HostZoomLevelsScaleResolvesIndexTargetsAndDepth()
    {
        var levels = LikeC4ZoomScale.Normalize(
        [
            new LikeC4ZoomLevel("far", "Far", 0.6, MaxDepth: 2),
            new LikeC4ZoomLevel("near", "Near", 0, MaxDepth: 0, Compact: true),
            new LikeC4ZoomLevel("deep", "Deep", 1.2, ShowEdgeLabels: true)
        ]);

        Assert.Equal(["near", "far", "deep"], levels.Select(level => level.Id));
        Assert.Equal(0, LikeC4ZoomScale.ResolveIndex(levels, 0.2));
        Assert.Equal(1, LikeC4ZoomScale.ResolveIndex(levels, 0.7));
        Assert.Equal(2, LikeC4ZoomScale.ResolveIndex(levels, 1.5));
        Assert.Equal(0, LikeC4ZoomScale.TargetZoom(levels, 0));
        Assert.Equal(0.9, LikeC4ZoomScale.TargetZoom(levels, 1), 6);
        Assert.Equal(1.4, LikeC4ZoomScale.TargetZoom(levels, 2), 6);
        Assert.True(LikeC4ZoomScale.IsDepthVisible(levels[0], 0));
        Assert.False(LikeC4ZoomScale.IsDepthVisible(levels[0], 1));
        Assert.True(LikeC4ZoomScale.IsDepthVisible(levels[1], 2));
        Assert.False(LikeC4ZoomScale.IsDepthVisible(levels[1], 3));
        Assert.True(LikeC4ZoomScale.IsDepthVisible(levels[2], 10));

        var custom = LikeC4ZoomScale.Normalize(
        [
            new LikeC4ZoomLevel("a", "A", 0, TargetZoom: 0.4),
            new LikeC4ZoomLevel("b", "B", 0.5, MaxDepth: -1)
        ]);
        Assert.Equal(0.4, LikeC4ZoomScale.TargetZoom(custom, 0), 6);
        Assert.Null(custom[1].MaxDepth);
        Assert.Equal(4, LikeC4ZoomScale.Normalize(null).Count);
    }

    [Fact]
    public void TokenRecordUsesCssVarAttributes()
    {
        var properties = typeof(LikeC4Tokens).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        Assert.NotEmpty(properties);
        Assert.All(properties, property =>
        {
            Assert.NotNull(property.GetCustomAttribute<CssVarAttribute>());
            Assert.Equal(typeof(string), property.PropertyType);
        });
    }
}
