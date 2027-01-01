using System.Globalization;
using Flare.Abstractions;
using Flare.Components;
using Flare.Abstractions.Tokens;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class FlareOtpFieldTests : FlareTestContext
{
    [Fact]
    public void RendersOneInputPerDigit()
    {
        var cut = Render<FlareOtpField>(p => p.Add(x => x.Length, 5));
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Otp.Root}"));
        Assert.Equal(5, cut.FindAll("input").Count);
    }

    [Fact]
    public void Required_MarksEveryCellAndTheFieldLabel()
    {
        var cut = Render<FlareOtpField>(p => p
            .Add(x => x.Length, 4)
            .Add(x => x.Label, "Code")
            .Add(x => x.Required, true));

        Assert.All(cut.FindAll("input"), input => Assert.NotNull(input.GetAttribute("required")));
        Assert.Contains(Css.Classes.Input.Required, cut.Find($".{Css.Classes.Input.Root}").ClassName ?? string.Empty);
    }

    [Fact]
    public void Typo_AppliesInlineTypographyToEveryCell()
    {
        var cut = Render<FlareOtpField>(p => p
            .Add(x => x.Length, 4)
            .Add(x => x.Typo, TypographyScale.TitleLarge));

        Assert.All(cut.FindAll("input"), input =>
        {
            var style = input.GetAttribute("style") ?? string.Empty;
            Assert.Contains($"font-size:var({Css.Tokens.Typography.TitleLarge.Size})", style);
            Assert.Contains($"font-weight:var({Css.Tokens.Typography.TitleLarge.Weight})", style);
        });
    }

    [Fact]
    public void SharedWellAndVariant_AreCarriedByTheGroupAndChrome()
    {
        var cut = Render<FlareOtpField>(p => p
            .Add(x => x.Length, 4)
            .Add(x => x.Label, "Code")
            .Add(x => x.Size, FlareSize.Lg)
            .Add(x => x.Variant, InputVariant.Outlined));

        var root = cut.Find($".{Css.Classes.Input.Root}");
        Assert.Contains(Css.Classes.Input.SizeLg, root.ClassList);
        Assert.Contains(Css.Classes.Input.VariantOutlined, root.ClassList);
        Assert.Contains(Css.Classes.Input.Field, cut.Find($".{Css.Classes.Otp.Root}").ClassList);
    }

    [Fact]
    public void NotRequired_LeavesTheCellsAndTheLabelPlain()
    {
        var cut = Render<FlareOtpField>(p => p.Add(x => x.Label, "Code"));

        Assert.All(cut.FindAll("input"), input => Assert.Null(input.GetAttribute("required")));
        Assert.DoesNotContain(Css.Classes.Input.Required, cut.Find($".{Css.Classes.Input.Root}").ClassName ?? string.Empty);
    }
}
