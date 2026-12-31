using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.Tests;

/// <summary>
/// Regression coverage for the TASK-1397 button and field-family audit fixes: validation context
/// resubscription, required chrome, RTL and id wiring, debounce/sign edge cases and render stability.
/// </summary>
public class FieldAndButtonAuditFixTests : FlareTestContext
{
    private sealed class BoundModel
    {
        public bool Accepted { get; set; }
        public string? Choice { get; set; }
        public bool Enabled { get; set; }
        public double Level { get; set; }
    }

    private sealed class ValidationHost : ComponentBase
    {
        [Parameter] public EditContext? Context { get; set; }
        [Parameter] public BoundModel Model { get; set; } = new();

        protected override void BuildRenderTree(RenderTreeBuilder b)
        {
            var model = Model;
            b.OpenComponent<CascadingValue<EditContext?>>(0);
            b.AddAttribute(1, "Value", Context);
            b.AddAttribute(2, "ChildContent", (RenderFragment)(c =>
            {
                c.OpenComponent<FlareCheckbox<bool>>(0);
                c.AddAttribute(1, "Label", "Accept");
                c.AddAttribute(2, "For", (Expression<Func<bool>>)(() => model.Accepted));
                c.CloseComponent();

                c.OpenComponent<FlareRadioGroup<string>>(10);
                c.AddAttribute(11, "Label", "Choice");
                c.AddAttribute(12, "For", (Expression<Func<string>>)(() => model.Choice!));
                c.CloseComponent();

                c.OpenComponent<FlareSwitch>(20);
                c.AddAttribute(21, "Label", "Enabled");
                c.AddAttribute(22, "For", (Expression<Func<bool>>)(() => model.Enabled));
                c.CloseComponent();

                c.OpenComponent<FlareSlider>(30);
                c.AddAttribute(31, "Label", "Level");
                c.AddAttribute(32, "For", (Expression<Func<double>>)(() => model.Level));
                c.CloseComponent();
            }));
            b.CloseComponent();
        }
    }

    private sealed class UncontrolledToggleHost : ComponentBase
    {
        [Parameter] public string? Marker { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder b)
        {
            b.OpenComponent<FlareToggleGroup<string>>(0);
            b.AddAttribute(1, "ChildContent", (RenderFragment)(c =>
            {
                c.OpenComponent<FlareToggleButton>(0);
                c.AddAttribute(1, "Value", "a");
                c.AddAttribute(2, "ChildContent", (RenderFragment)(x => x.AddContent(0, "A")));
                c.CloseComponent();
            }));
            b.CloseComponent();
        }
    }

    [Fact]
    public async Task ValidationStateChanges_FollowAReplacedEditContext()
    {
        var firstModel = new BoundModel();
        var secondModel = new BoundModel();
        var first = new EditContext(firstModel);
        var second = new EditContext(secondModel);
        var cut = Render<ValidationHost>(p => p
            .Add(x => x.Context, first)
            .Add(x => x.Model, firstModel));

        cut.Render(p => p
            .Add(x => x.Context, second)
            .Add(x => x.Model, secondModel));

        var store = new ValidationMessageStore(second);
        await cut.InvokeAsync(() =>
        {
            store.Add(new FieldIdentifier(secondModel, nameof(BoundModel.Accepted)), "accept required");
            store.Add(new FieldIdentifier(secondModel, nameof(BoundModel.Choice)), "choice required");
            store.Add(new FieldIdentifier(secondModel, nameof(BoundModel.Enabled)), "enabled required");
            store.Add(new FieldIdentifier(secondModel, nameof(BoundModel.Level)), "level required");
            second.NotifyValidationStateChanged();
        });

        cut.WaitForAssertion(() =>
        {
            Assert.Contains("accept required", cut.Markup);
            Assert.Contains("choice required", cut.Markup);
            Assert.Contains("enabled required", cut.Markup);
            Assert.Contains("level required", cut.Markup);
        });
    }

    [Fact]
    public void RequiredField_MarksTheSharedChromeRoot()
    {
        var cut = Render<FlareField<string>>(p => p
            .Add(x => x.Label, "Name")
            .Add(x => x.Required, true));

        Assert.Contains(Css.Classes.Input.Required, cut.Find($".{Css.Classes.Input.Root}").ClassName);
    }

    [Fact]
    public void RequiredSelect_AndNumericField_MarkTheSharedChromeRoot()
    {
        var select = Render<FlareSelect<string>>(p => p
            .Add(x => x.Label, "Pick")
            .Add(x => x.Required, true));
        var numeric = Render<FlareNumericField<int>>(p => p
            .Add(x => x.Label, "Count")
            .Add(x => x.Required, true));

        Assert.Contains(Css.Classes.Input.Required, select.Find($".{Css.Classes.Input.Root}").ClassName);
        Assert.Contains(Css.Classes.Input.Required, numeric.Find($".{Css.Classes.Input.Root}").ClassName);
    }

    [Fact]
    public void HelperTextOnFocus_DescribesOnlyTheRenderedHelper()
    {
        var cut = Render<FlareField<string>>(p => p
            .Add(x => x.Label, "Name")
            .Add(x => x.HelperText, "hint")
            .Add(x => x.HelperTextOnFocus, true));

        Assert.Null(cut.Find("input").GetAttribute("aria-describedby"));

        cut.Find("input").Focus();

        var helper = cut.Find($".{Css.Classes.Input.Helper}");
        Assert.Equal("hint", helper.TextContent);
        Assert.Equal(helper.Id, cut.Find("input").GetAttribute("aria-describedby"));
    }

    [Fact]
    public void MaskedField_UsesConsumerInputIdForTheLabel()
    {
        var cut = Render<FlareMaskedField>(p => p
            .Add(x => x.Label, "Phone")
            .Add(x => x.InputAttributes, new Dictionary<string, object> { ["id"] = "custom-mask" }));

        Assert.Equal("custom-mask", cut.Find("input").Id);
        Assert.Equal("custom-mask", cut.Find("label").GetAttribute("for"));
    }

    [Fact]
    public void OtpField_SurvivesValueClearedToNull()
    {
        var cut = Render<FlareOtpField>(p => p
            .Add(x => x.Length, 4)
            .Add(x => x.Value, "12"));

        cut.Render(p => p
            .Add(x => x.Length, 4)
            .Add(x => x.Value, null!));

        Assert.All(cut.FindAll("input"), i => Assert.True(string.IsNullOrEmpty(i.GetAttribute("value"))));
    }

    [Fact]
    public void ImmediateField_DoesNotPublishTwiceOnBlur()
    {
        var calls = 0;
        var cut = Render<FlareTextInput>(p => p
            .Add(x => x.Immediate, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => calls++)));

        var input = cut.Find("input");
        input.Input("abc");
        input.Change("abc");

        Assert.Equal(1, calls);
    }

    [Fact]
    public void SliderWheel_SnapsToTheStepGrid()
    {
        double? changed = null;
        var cut = Render<FlareSlider>(p => p
            .Add(x => x.MouseWheel, true)
            .Add(x => x.Step, 0.1)
            .Add(x => x.Value, 0.2)
            .Add(x => x.ValueChanged, (double v) => changed = v));

        cut.Find($".{Css.Classes.Slider.TrackArea}").TriggerEvent("onwheel", new WheelEventArgs { DeltaY = -1 });

        Assert.Equal(0.3, changed);
    }

    [Fact]
    public void TimeSpanSignToggle_WorksAtZero()
    {
        TimeSpan? changed = new TimeSpan(1, 0, 0);
        var cut = Render<FlareTimeSpanPicker>(p => p
            .Add(x => x.Negatable, true)
            .Add(x => x.Value, TimeSpan.Zero)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<TimeSpan?>(this, v => changed = v)));

        cut.Find($".{Css.Classes.TimeSpanField.Sign}").Click();

        Assert.Equal(TimeSpan.Zero, changed);
        Assert.Equal("true", cut.Find($".{Css.Classes.TimeSpanField.Sign}").GetAttribute("aria-pressed"));
    }

    [Fact]
    public void TagField_SeparatorCommitsTheTypedText_NotTheHighlightedSuggestion()
    {
        IReadOnlyList<string>? tags = null;
        var cut = Render<FlareTagField<string>>(p => p
            .Add(x => x.Suggestions, new[] { "apple", "apricot" })
            .Add(x => x.ValuesChanged, EventCallback.Factory.Create<IReadOnlyList<string>>(this, v => tags = v)));

        var input = cut.Find("input");
        input.Input("ap");
        cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll($".{Css.Classes.Listbox.Option}")));
        cut.Find("input").KeyDown(new KeyboardEventArgs { Key = "," });

        Assert.NotNull(tags);
        Assert.Contains("ap", tags);
        Assert.DoesNotContain("apple", tags);
    }

    [Fact]
    public void TagField_PickingASuggestion_ClosesTheList()
    {
        var cut = Render<FlareTagField<string>>(p => p
            .Add(x => x.Suggestions, new[] { "apple", "apricot" }));

        cut.Find("input").Input("ap");
        cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll($".{Css.Classes.Listbox.Option}")));
        cut.FindAll($".{Css.Classes.Listbox.Option}")[0].Click();

        Assert.Empty(cut.FindAll($".{Css.Classes.Listbox.Root}"));
        Assert.Single(cut.FindAll($".{Css.Classes.Multiselect.Chip}"));
    }

    [Fact]
    public void Combobox_NonStringCustomValueWithoutFactory_IsRejected()
    {
        var calls = 0;
        var cut = Render<FlareCombobox<int>>(p => p
            .Add(x => x.Items, new[] { 10, 20 })
            .Add(x => x.AllowsCustomValue, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<int>(this, _ => calls++)));

        var input = cut.Find("input");
        input.Focus();
        input.Input("5");
        input.KeyDown(new KeyboardEventArgs { Key = "Enter" });

        Assert.Equal(0, calls);
    }

    [Fact]
    public void Select_SearchableEscape_ClearsTheQueryForTheNextOpen()
    {
        var cut = Render<FlareSelect<string>>(p => p
            .Add(x => x.Items, new[] { "Apple", "Banana", "Cherry", "Date" })
            .Add(x => x.Searchable, true));

        var search = cut.Find($".{Css.Classes.Select.Search}");
        search.Input("Ban");
        cut.WaitForAssertion(() => Assert.Single(cut.FindAll($".{Css.Classes.Select.Option}")));
        cut.Find($".{Css.Classes.Select.Search}").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        cut.Find($".{Css.Classes.Select.Control}").Click();
        cut.WaitForAssertion(() => Assert.Equal(4, cut.FindAll($".{Css.Classes.Select.Option}").Count));
        Assert.True(string.IsNullOrEmpty(cut.Find($".{Css.Classes.Select.Search}").GetAttribute("value")));
    }

    [Fact]
    public void ToggleGroup_UncontrolledSelection_SurvivesAParentRender()
    {
        var cut = Render<UncontrolledToggleHost>(p => p.Add(x => x.Marker, "one"));
        var pressed = cut.Find($"button.{Css.Classes.Button.Root}");
        pressed.Click();
        Assert.Equal("true", cut.Find($"button.{Css.Classes.Button.Root}").GetAttribute("aria-pressed"));

        cut.Render(p => p.Add(x => x.Marker, "two"));

        Assert.Equal("true", cut.Find($"button.{Css.Classes.Button.Root}").GetAttribute("aria-pressed"));
    }

    [Fact]
    public void FloatingActionButton_SpeedDial_KeepsStyleOnItsRoot()
    {
        var cut = Render<FlareFloatingActionButton>(p => p
            .Add(x => x.AriaLabel, "Actions")
            .Add(x => x.Style, "color:red")
            .Add(x => x.ChildContent, (RenderFragment)(b =>
            {
                b.OpenComponent<FlareFloatingActionMenu>(0);
                b.CloseComponent();
            })));

        Assert.Equal("color:red", cut.Find($".{Css.Classes.FabMenu.Wrapper}").GetAttribute("style"));
    }
}
