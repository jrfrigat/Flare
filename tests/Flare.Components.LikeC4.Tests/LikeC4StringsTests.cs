using Flare.Components.LikeC4;

namespace Flare.Components.LikeC4.Tests;

public sealed class LikeC4StringsTests : LikeC4TestBase
{
    [Theory]
    [InlineData("en-US", "Overview", "Fit")]
    [InlineData("ru-RU", "\u041E\u0431\u0437\u043E\u0440", "\u041F\u043E\u043A\u0430\u0437\u0430\u0442\u044C \u0432\u0441\u0451")]
    [InlineData("fr-FR", "Overview", "Fit")]
    public void ResourcesUseUiCultureWithEnglishFallback(string culture, string overview, string fit)
    {
        using var ui = new LikeC4UiCulture(culture);
        Assert.Equal(overview, LikeC4Strings.Overview);
        Assert.Equal(fit, LikeC4Strings.Fit);
    }

    [Fact]
    public void EveryStaticStringResolvesToText()
    {
        var values = new[]
        {
            LikeC4Strings.Overview, LikeC4Strings.Containers, LikeC4Strings.Components, LikeC4Strings.Details,
            LikeC4Strings.Fit, LikeC4Strings.ZoomIn, LikeC4Strings.ZoomOut, LikeC4Strings.Legend,
            LikeC4Strings.Views, LikeC4Strings.Flows, LikeC4Strings.NoFlow, LikeC4Strings.PreviousFlow,
            LikeC4Strings.NextFlow, LikeC4Strings.Steps, LikeC4Strings.Outgoing, LikeC4Strings.Incoming,
            LikeC4Strings.Tags, LikeC4Strings.Metadata, LikeC4Strings.Technology, LikeC4Strings.Columns,
            LikeC4Strings.Empty, LikeC4Strings.ParseError, LikeC4Strings.AriaLabel, LikeC4Strings.FlowsUsing,
            LikeC4Strings.Focus, LikeC4Strings.FocusHint, LikeC4Strings.ShowAll, LikeC4Strings.Back
        };
        Assert.All(values, text => Assert.False(string.IsNullOrWhiteSpace(text)));
        Assert.All(values, text => Assert.DoesNotContain("LikeC4_", text, StringComparison.Ordinal));
    }

    [Fact]
    public void FocusTitleFormatsTheElementName()
    {
        using var ui = new LikeC4UiCulture("en-US");
        Assert.Contains("Web shop", LikeC4Strings.FocusTitle("Web shop"));
        using var ru = new LikeC4UiCulture("ru-RU");
        Assert.Contains("Web shop", LikeC4Strings.FocusTitle("Web shop"));
        Assert.Contains("\u0421\u0432\u044F\u0437\u0438", LikeC4Strings.FocusTitle("Web shop"));
    }

    [Fact]
    public void GetReturnsTheKeyForAnUnknownResource()
    {
        Assert.Equal("LikeC4_Missing", LikeC4Strings.Get("LikeC4_Missing"));
    }
}
