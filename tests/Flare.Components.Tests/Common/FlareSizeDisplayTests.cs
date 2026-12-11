using Flare.Abstractions;

namespace Flare.Components.Tests;

public class FlareSizeDisplayTests : FlareTestContext
{
    [Fact]
    public void Avatar_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareAvatar>(a => a.Add(x => x.Text, "AB")));

        Assert.Contains(Css.Classes.Avatar.SizeSm, cut.Find($".{Css.Classes.Avatar.Root}").ClassName);
    }

    [Fact]
    public void Avatar_ExplicitSizeBeatsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlareAvatar>(a => a
                .Add(x => x.Size, FlareSize.Lg)
                .Add(x => x.Text, "AB")));

        Assert.Contains(Css.Classes.Avatar.SizeLg, cut.Find($".{Css.Classes.Avatar.Root}").ClassName);
    }

    [Fact]
    public void AvatarGroup_OverflowBadgeInheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareAvatarGroup>(g => g
                .Add(x => x.Max, 1)
                .AddChildContent(builder =>
                {
                    builder.OpenComponent<FlareAvatar>(0);
                    builder.AddAttribute(1, nameof(FlareAvatar.Text), "A");
                    builder.CloseComponent();
                    builder.OpenComponent<FlareAvatar>(2);
                    builder.AddAttribute(3, nameof(FlareAvatar.Text), "B");
                    builder.CloseComponent();
                })));

        Assert.Contains(Css.Classes.Avatar.SizeSm,
            cut.Find($".{Css.Classes.Avatar.GroupOverflow}").ClassName);
    }

    [Fact]
    public void Badge_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareBadge>(b => b
                .Add(x => x.Standalone, true)
                .Add(x => x.Text, "5")));

        Assert.Contains(Css.Classes.Badge.SizeSm, cut.Find($".{Css.Classes.Badge.Root}").ClassName);
    }

    [Fact]
    public void Chip_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareChip>(c => c.Add(x => x.Label, "Tag")));

        Assert.Contains(Css.Classes.Chip.SizeSm, cut.Find($".{Css.Classes.Chip.Root}").ClassName);
    }

    [Fact]
    public void Pagination_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlarePagination>(pagination => pagination
                .Add(x => x.TotalItems, 100)
                .Add(x => x.PageSize, 10)));

        Assert.Contains(Css.Classes.Pagination.SizeSm, cut.Find($".{Css.Classes.Pagination.Root}").ClassName);
    }

    [Fact]
    public void Progress_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareProgressLinear>(progress => progress.Add(x => x.Value, 40)));

        Assert.Contains(Css.Classes.Progress.SizeSm, cut.Find($".{Css.Classes.Progress.Root}").ClassName);
    }

    [Fact]
    public void Meter_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareMeter>());

        Assert.Contains(Css.Classes.Meter.SizeSm, cut.Find($".{Css.Classes.Meter.Root}").ClassName);
    }

    [Fact]
    public void Stat_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareStat>(s => s
                .Add(x => x.Value, "42")
                .Add(x => x.Label, "Answer")));

        Assert.Contains(Css.Classes.Stat.SizeSm, cut.Find($".{Css.Classes.Stat.Root}").ClassName);
    }

    [Fact]
    public void DisplayControls_KeepDefaultsWithoutScope()
    {
        Assert.Contains(Css.Classes.Badge.SizeMd,
            Render<FlareBadge>(b => b.Add(x => x.Standalone, true).Add(x => x.Text, "5"))
                .Find($".{Css.Classes.Badge.Root}").ClassName);
        Assert.Contains(Css.Classes.Chip.SizeMd,
            Render<FlareChip>(c => c.Add(x => x.Label, "Tag"))
                .Find($".{Css.Classes.Chip.Root}").ClassName);
    }
}
