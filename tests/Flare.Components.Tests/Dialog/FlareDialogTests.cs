using Flare.Infrastructure;
using Flare.Abstractions;
using Flare.Components.Resources;
using Flare.Theming;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Flare.Components.Tests;

public class FlareDialogTests : FlareTestContext
{
    [Fact]
    public void DraggableHeaderAndResizerAreKeyboardReachableAndTheCloseReservesHeaderSpace()
    {
        var cut = Render<FlareDialog>(p => p
            .Add(x => x.Visible, true)
            .Add(x => x.Title, "Title")
            .Add(x => x.Draggable, true)
            .Add(x => x.Resizable, true)
            .Add(x => x.ShowCloseButton, true));

        var header = cut.Find($".{Css.Classes.Dialog.Header}");
        Assert.Equal("0", header.GetAttribute("tabindex"));
        Assert.Equal(FlareStrings.Dialog_Move, header.GetAttribute("aria-label"));

        var resizer = cut.Find($".{Css.Classes.Dialog.Resizer}");
        Assert.Equal("0", resizer.GetAttribute("tabindex"));
        Assert.Equal("separator", resizer.GetAttribute("role"));
        Assert.Equal(FlareStrings.Dialog_Resize, resizer.GetAttribute("aria-label"));

        Assert.Contains(Css.Classes.Dialog.HasClose, cut.Find($".{Css.Classes.Dialog.Root}").ClassName);
    }

    [Fact]
    public void ActionsAreaMarksTheDialogAndRendersItsContent()
    {
        var cut = Render<FlareDialog>(p => p
            .Add(x => x.Visible, true)
            .Add(x => x.ActionsContent, (RenderFragment)(builder => builder.AddContent(0, "OK"))));

        Assert.Contains(Css.Classes.Dialog.HasActions, cut.Find($".{Css.Classes.Dialog.Root}").ClassName);
        Assert.Equal("OK", cut.Find($".{Css.Classes.Dialog.Actions}").TextContent);
    }

    [Fact]
    public void HiddenWhenVisibleFalse()
    {
        var cut = Render<FlareDialog>(p => p
            .Add(x => x.Visible, false));

        Assert.Empty(cut.FindAll($".{Css.Classes.Dialog.Scrim}"));
    }

    [Fact]
    public void RendersWhenVisibleTrue()
    {
        var cut = Render<FlareDialog>(p => p
            .Add(x => x.Visible, true));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Dialog.Scrim}"));
    }

    [Fact]
    public void RendersTitle_WhenProvided()
    {
        var cut = Render<FlareDialog>(p => p
            .Add(x => x.Visible, true)
            .Add(x => x.Title, "Confirm Action"));

        Assert.Contains("Confirm Action", cut.Find($".{Css.Classes.Dialog.Title}").TextContent);
    }

    [Fact]
    public void RendersChildContent_WhenVisible()
    {
        var cut = Render<FlareDialog>(p => p
            .Add(x => x.Visible, true)
            .AddChildContent("<p id=\"dialog-body\">Body</p>"));

        Assert.NotEmpty(cut.FindAll("#dialog-body"));
    }

    [Fact]
    public void TitledDialog_LabelledByTitle_NoAriaLabel()
    {
        var cut = Render<FlareDialog>(p => p
            .Add(x => x.Visible, true)
            .Add(x => x.Title, "Confirm"));

        var panel = cut.Find("[role=dialog]");
        Assert.True(panel.HasAttribute("aria-labelledby"));
        Assert.False(panel.HasAttribute("aria-label"));
    }

    [Fact]
    public void HeaderlessDialog_HasNoDanglingLabelledBy_UsesAriaLabel()
    {
        var cut = Render<FlareDialog>(p => p
            .Add(x => x.Visible, true)
            .Add(x => x.AriaLabel, "Quick action")
            .AddChildContent("<p>Body</p>"));

        var panel = cut.Find("[role=dialog]");
        // No title -> must not point aria-labelledby at a non-existent element
        Assert.False(panel.HasAttribute("aria-labelledby"));
        Assert.Equal("Quick action", panel.GetAttribute("aria-label"));
    }

    [Fact]
    public void HeaderContent_RendersInsideTheHeaderAfterTheTitle()
    {
        var cut = Render<FlareDialog>(p => p
            .Add(x => x.Visible, true)
            .Add(x => x.Title, "Export")
            .Add(x => x.HeaderContent, (RenderFragment)(b =>
                b.AddMarkupContent(0, "<button id=\"header-action\">Help</button>"))));

        var header = cut.Find($".{Css.Classes.Dialog.Header}");
        Assert.Contains(Css.Classes.Dialog.HeaderWithContent, header.ClassName);

        var content = header.QuerySelector($".{Css.Classes.Dialog.HeaderContent}");
        Assert.NotNull(content);
        Assert.Equal("header-action", content!.QuerySelector("button")!.Id);
        Assert.NotNull(header.QuerySelector($".{Css.Classes.Dialog.Title}"));
        // The title comes first, the host controls after it, in the same header row.
        Assert.Same(content, header.Children[1]);
    }

    [Fact]
    public void HeaderContent_WithoutTitle_RendersHeaderButKeepsAriaLabel()
    {
        var cut = Render<FlareDialog>(p => p
            .Add(x => x.Visible, true)
            .Add(x => x.AriaLabel, "Quick action")
            .Add(x => x.HeaderContent, (RenderFragment)(b =>
                b.AddMarkupContent(0, "<button id=\"header-action\">Help</button>"))));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Dialog.Header}"));
        Assert.NotEmpty(cut.FindAll("#header-action"));

        var panel = cut.Find("[role=dialog]");
        Assert.False(panel.HasAttribute("aria-labelledby"));
        Assert.Equal("Quick action", panel.GetAttribute("aria-label"));
    }

    [Fact]
    public void WithoutHeaderContent_TheHeaderKeepsItsPlainLayout()
    {
        var cut = Render<FlareDialog>(p => p
            .Add(x => x.Visible, true)
            .Add(x => x.Title, "Plain"));

        var header = cut.Find($".{Css.Classes.Dialog.Header}");
        Assert.DoesNotContain(Css.Classes.Dialog.HeaderWithContent, header.ClassName);
        Assert.Empty(header.QuerySelectorAll($".{Css.Classes.Dialog.HeaderContent}"));
    }

    [Fact]
    public void DefaultSize_HasMdClass()
    {
        var cut = Render<FlareDialog>(p => p
            .Add(x => x.Visible, true));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Dialog.SizeMd}"));
    }
}
