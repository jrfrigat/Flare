

namespace Flare.Components.Tests;

// Legend, animation, orientation and heatmap tests for charts.
public partial class FlareChartTests : FlareTestContext
{
    [Fact]
    public void LegendPosition_Left_UsesRowBody()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.Line)
            .Add(x => x.Data, _data)
            .Add(x => x.LegendPosition, ChartLegendPosition.Left));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Chart.BodyRow}"));
    }

    // --- Phase 4: animation, heatmap, a11y ---------------------------------------------------

    [Fact]
    public void Animate_AddsModifier_AndAnimationClasses()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.Bar)
            .Add(x => x.Data, _data)
            .Add(x => x.Animate, true));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Chart.Animate}"));
        Assert.NotEmpty(cut.FindAll($"rect.{Css.Classes.Chart.Bar}"));
    }

    [Fact]
    public void Line_CarriesAnimationClass_AndPathLength()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.Line)
            .Add(x => x.Data, _data));

        var line = cut.Find($"path.{Css.Classes.Chart.Line}");
        Assert.Equal("1", line.GetAttribute("pathLength"));
    }

    [Fact]
    public void HeatMap_RendersCellPerValue()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.HeatMap)
            .Add(x => x.Data, new ChartData([
                new ChartSeries("Mon", [1, 2, 3]),
                new ChartSeries("Tue", [4, 5, 6]),
            ], ["A", "B", "C"])));

        Assert.Equal(6, cut.FindAll($"rect.{Css.Classes.Chart.Cell}").Count); // 2 rows x 3 cols
        // The legend is the only way to hide a row, so a heat map carries one like every other type.
        Assert.Equal(2, cut.FindAll($".{Css.Classes.Chart.LegendItem}").Count);
    }

    [Fact]
    public void DataTable_RendersHiddenTable_ForScreenReaders()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.Line)
            .Add(x => x.Data, _data)
            .Add(x => x.DataTable, true));

        var table = cut.Find($"table.{Css.Classes.Chart.Table}");
        Assert.Equal(4, table.QuerySelectorAll("tbody tr").Length); // one row per category
    }

    // --- Deferred set 1-5: bubble, rose, polar-area, combo, trend line, annotations ----------

    [Fact]
    public void Bubble_SizesCirclesByRadiusWeight()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.Bubble)
            .Add(x => x.Data, new ChartData([
                new ChartSeries("S", System.Array.Empty<double>(), Points:
                [
                    new ChartPoint(1, 2, 1), new ChartPoint(3, 5, 8),
                ]),
            ])));

        var circles = cut.FindAll("circle:not([fill='transparent'])");
        Assert.Equal(2, circles.Count);
        double r0 = double.Parse(circles[0].GetAttribute("r")!, System.Globalization.CultureInfo.InvariantCulture);
        double r1 = double.Parse(circles[1].GetAttribute("r")!, System.Globalization.CultureInfo.InvariantCulture);
        Assert.True(r1 > r0); // the R=8 bubble is larger than R=1
    }

    [Fact]
    public void Rose_RendersSectorPath_PerSeries()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.Rose)
            .Add(x => x.Data, new ChartData([
                new ChartSeries("A", [3]), new ChartSeries("B", [7]), new ChartSeries("C", [5]),
            ])));

        Assert.Equal(3, cut.FindAll("path").Count(p => (p.GetAttribute("style") ?? "").Contains("fill:")));
    }

    [Fact]
    public void PolarArea_RendersWedges_AndGridRings()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.PolarArea)
            .Add(x => x.Data, new ChartData([
                new ChartSeries("A", [3]), new ChartSeries("B", [7]),
            ])));

        Assert.Equal(2, cut.FindAll("path").Count(p => (p.GetAttribute("style") ?? "").Contains("fill-opacity")));
        Assert.NotEmpty(cut.FindAll("circle")); // radial grid rings
    }

    [Fact]
    public void Combo_RendersBarsAndLine_PerSeriesKind()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.Combo)
            .Add(x => x.Data, new ChartData([
                new ChartSeries("Volume", [10, 20, 15, 25], Kind: ChartSeriesKind.Bar),
                new ChartSeries("Trend", [12, 18, 16, 22], Kind: ChartSeriesKind.Line),
            ], ["q1", "q2", "q3", "q4"])));

        Assert.Equal(4, cut.FindAll($"rect.{Css.Classes.Chart.Bar}").Count); // bar series
        Assert.NotEmpty(cut.FindAll($"path.{Css.Classes.Chart.Line}"));       // line series
    }

    [Fact]
    public void TrendLine_AddsDashedRegressionLine()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.Line)
            .Add(x => x.Data, _data)
            .Add(x => x.TrendLine, true));

        // The dash is the THEME's now, so it rides in the style as a token rather than as a
        // stroke-dasharray presentation attribute - which a theme could not have overridden.
        Assert.Contains(cut.FindAll("line"),
            l => (l.GetAttribute("style") ?? "").Contains($"stroke-dasharray:var({Css.Tokens.Chart.TrendDash})"));
    }

    [Fact]
    public void Annotations_DrawHorizontalThresholdLine()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.Line)
            .Add(x => x.Data, _data)
            .Add(x => x.Annotations, new[]
            {
                ChartAnnotation.Threshold(5, "Target"),
            }));

        Assert.Contains(cut.FindAll("line"),
            l => (l.GetAttribute("style") ?? "").Contains($"stroke-dasharray:var({Css.Tokens.Chart.AnnotationDash})"));
        Assert.Contains(cut.FindAll("text"), t => (t.TextContent ?? "").Contains("Target"));
    }

    [Fact]
    public void SeriesColors_ComeFromTheChartPalette_NotTheSemanticRoles()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.Bar)
            .Add(x => x.Data, new ChartData(
                [
                    new ChartSeries("A", [1]), new ChartSeries("B", [2]),
                    new ChartSeries("C", [3]), new ChartSeries("D", [4]),
                ],
                ["x"])));

        var fills = cut.FindAll("rect")
            .Select(r => r.GetAttribute("style") ?? "")
            .Where(s => s.Contains("fill:"))
            .ToList();

        Assert.Equal(4, fills.Count);
        Assert.All(fills, s => Assert.Contains("fill:var(--flare-chart-series-", s));

        // The point of the palette. Series four used to be painted with the ERROR role, so a four-series
        // chart drew its fourth series in the color the design system reserves for failure - and a theme
        // could not widen the ramp without repainting every button on the page.
        Assert.DoesNotContain(fills, s => s.Contains("--flare-color-"));
    }

    [Fact]
    public void SeriesColor_Override_WinsOverThePalette()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.Bar)
            .Add(x => x.Data, new ChartData([new ChartSeries("A", [1], Color: "rebeccapurple")], ["x"])));

        var fill = cut.FindAll("rect")
            .Select(r => r.GetAttribute("style") ?? "")
            .First(s => s.Contains("fill:"));

        Assert.Contains("fill:rebeccapurple", fill);
    }

    [Fact]
    public void HeatMap_Ramp_IsTokenDriven()
    {
        var cut = Render<FlareChart>(p => p
            .Add(x => x.Type, ChartType.HeatMap)
            .Add(x => x.Data, new ChartData([new ChartSeries("r", [0, 10])], ["a", "b"])));

        var cells = cut.FindAll($"rect.{Css.Classes.Chart.Cell}");
        Assert.Equal(2, cells.Count);
        // The intensity still encodes the value; what changed is that the hue and both ends of the ramp
        // are the theme's, instead of the primary role with a 0.12..1 opacity range baked into the render.
        Assert.All(cells, c => Assert.Contains($"fill:var({Css.Tokens.Chart.RampColor})", c.GetAttribute("style") ?? ""));
        Assert.NotEqual(
            cells[0].GetAttribute("style"),
            cells[1].GetAttribute("style"));
    }
}
