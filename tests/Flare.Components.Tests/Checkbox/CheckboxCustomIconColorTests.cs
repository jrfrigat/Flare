using Flare.Abstractions;
using Flare.Components;
using Flare.Icons;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class CheckboxCustomIconColorTests : FlareTestContext
{
    private static RenderFragment Icon(FlareIcon value, FlareColor color = default) => builder =>
    {
        builder.OpenComponent<FlareIconView>(0);
        builder.AddAttribute(1, nameof(FlareIconView.Value), value);
        if (!color.IsDefault) builder.AddAttribute(2, nameof(FlareIconView.Color), color);
        builder.CloseComponent();
    };

    private IRenderedComponent<FlareCheckbox<bool>> RenderChecked(FlareColor color, RenderFragment? icon = null, bool value = true)
        => Render<FlareCheckbox<bool>>(p => p
            .Add(x => x.Value, value)
            .Add(x => x.Color, color)
            .Add(x => x.CheckedIcon, icon ?? Icon(FlareIcons.Favorite)));

    [Fact]
    public void CheckedRoleColor_LivesOnTheIndicator()
    {
        var cut = RenderChecked(FlareColor.Secondary);

        var label = cut.Find("label");
        var indicator = cut.Find($".{Css.Classes.Checkbox.Indicator}");
        Assert.DoesNotContain(Css.Classes.Color.Secondary, label.ClassList);
        Assert.Contains(Css.Classes.Color.Secondary, indicator.ClassList);
    }

    [Fact]
    public void UncheckedRoleColor_IsNotAppliedToTheLabelOrIndicator()
    {
        var cut = RenderChecked(FlareColor.Secondary, value: false);

        var label = cut.Find("label");
        var indicator = cut.Find($".{Css.Classes.Checkbox.Indicator}");
        Assert.DoesNotContain(Css.Classes.Color.Secondary, label.ClassList);
        Assert.DoesNotContain(Css.Classes.Color.Secondary, indicator.ClassList);
    }

    [Fact]
    public void IndeterminateRoleColor_LivesOnTheIndicator()
    {
        var cut = Render<FlareCheckbox<bool?>>(p => p
            .Add(x => x.Value, (bool?)null)
            .Add(x => x.Color, FlareColor.Secondary)
            .Add(x => x.CheckedIcon, Icon(FlareIcons.Favorite)));

        var label = cut.Find("label");
        var indicator = cut.Find($".{Css.Classes.Checkbox.Indicator}");
        Assert.DoesNotContain(Css.Classes.Color.Secondary, label.ClassList);
        Assert.Contains(Css.Classes.Color.Secondary, indicator.ClassList);
        Assert.Contains(Css.Classes.Checkbox.IndicatorIndeterminate, indicator.ClassList);
    }

    [Fact]
    public void CheckedCustomColor_InlinesTokensOnTheIndicatorOnly()
    {
        var color = FlareColor.Custom("#ff0000");
        var cut = RenderChecked(color);

        var label = cut.Find("label");
        var indicator = cut.Find($".{Css.Classes.Checkbox.Indicator}");
        Assert.Null(label.GetAttribute("style"));
        var style = indicator.GetAttribute("style") ?? string.Empty;
        Assert.Contains($"{Css.Tokens.LocalColor.Main}:#ff0000", style);
        Assert.Contains($"{Css.Tokens.LocalColor.On}:", style);
    }

    [Fact]
    public void UncheckedCustomColor_LeavesTheIndicatorUnstyled()
    {
        var cut = RenderChecked(FlareColor.Custom("#ff0000"), value: false);

        var label = cut.Find("label");
        var indicator = cut.Find($".{Css.Classes.Checkbox.Indicator}");
        Assert.Null(label.GetAttribute("style"));
        Assert.Null(indicator.GetAttribute("style"));
    }

    [Fact]
    public void ExplicitIconColor_IsRenderedOnTheIcon()
    {
        var cut = RenderChecked(FlareColor.Secondary, Icon(FlareIcons.Favorite, FlareColor.Error));

        var icon = cut.Find($".{Css.Classes.Icon.Root}");
        Assert.Contains(Css.Classes.Color.Error, icon.ClassList);
    }

    [Fact]
    public void WithoutCustomIcons_RoleColorStaysOnTheLabel()
    {
        var cut = Render<FlareCheckbox<bool>>(p => p
            .Add(x => x.Value, true)
            .Add(x => x.Color, FlareColor.Secondary));

        Assert.Contains(Css.Classes.Color.Secondary, cut.Find("label").ClassList);
    }
}
