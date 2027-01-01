using System.ComponentModel.DataAnnotations;
using Flare.Abstractions;
using Flare.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Flare.Components.Tests;

public class FlareFormBuilderTests : FlareTestContext
{
    private enum ContactKind { Support, Sales, Billing }

    private sealed class Person
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
    }

    private sealed class Profile
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = "";

        [Range(1, 120, ErrorMessage = "Age out of range")]
        public int Age { get; set; }

        public decimal Balance { get; set; }
        public DateOnly BirthDate { get; set; }
        [Required(ErrorMessage = "Anniversary is required")]
        public DateOnly? Anniversary { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ContactKind Kind { get; set; }
        public ContactKind? OptionalKind { get; set; }
        public Guid Token { get; set; }
        public bool Active { get; set; }
        public bool? Agreed { get; set; }
        [FlareFormField(Ignore = true)]
        public string Secret { get; set; } = "";
    }

    [Fact]
    public void RendersFieldsAndSubmitButton()
    {
        var cut = Render<FlareFormBuilder<Person>>(p => p
            .Add(x => x.Model, new Person()));
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Formbuilder.Root}"));
        Assert.NotEmpty(cut.FindAll("input"));        // a field per model property
        Assert.NotEmpty(cut.FindAll("button[type=submit]"));
    }

    [Fact]
    public void RendersATypedControlPerPropertyType()
    {
        var cut = Render<FlareFormBuilder<Profile>>(p => p
            .Add(x => x.Model, new Profile()));

        Assert.Single(cut.FindComponents<FlareField<string>>());
        Assert.Single(cut.FindComponents<FlareField<Guid>>());
        Assert.Single(cut.FindComponents<FlareNumericField<int>>());
        Assert.Single(cut.FindComponents<FlareNumericField<decimal>>());
        Assert.Equal(2, cut.FindComponents<FlareDatePicker>().Count);
        Assert.Equal(2, cut.FindComponents<FlareDateTimePicker>().Count);
        Assert.Single(cut.FindComponents<FlareSelect<ContactKind>>());
        Assert.Single(cut.FindComponents<FlareSelect<ContactKind?>>());
        Assert.Single(cut.FindComponents<FlareCheckbox<bool>>());
        Assert.Single(cut.FindComponents<FlareCheckbox<bool?>>());
        Assert.DoesNotContain("Secret", cut.Markup);
    }

    [Fact]
    public async Task TypedFieldsWriteBackToTheModel()
    {
        var model = new Profile { Token = Guid.Empty };
        var cut = Render<FlareFormBuilder<Profile>>(p => p.Add(x => x.Model, model));

        var text = cut.FindComponent<FlareField<string>>();
        await cut.InvokeAsync(() => text.Instance.ValueChanged.InvokeAsync("Ada"));
        Assert.Equal("Ada", model.Name);

        var number = cut.FindComponent<FlareNumericField<int>>();
        await cut.InvokeAsync(() => number.Instance.ValueChanged.InvokeAsync(36));
        Assert.Equal(36, model.Age);

        var date = cut.FindComponents<FlareDatePicker>().Single(c => c.Instance.Label == "Birth Date");
        await cut.InvokeAsync(() => date.Instance.ValueChanged.InvokeAsync(new DateOnly(1990, 5, 17)));
        Assert.Equal(new DateOnly(1990, 5, 17), model.BirthDate);

        var optionalDate = cut.FindComponents<FlareDatePicker>().Single(c => c.Instance.Label == "Anniversary");
        await cut.InvokeAsync(() => optionalDate.Instance.ValueChanged.InvokeAsync(new DateOnly(2020, 6, 1)));
        Assert.Equal(new DateOnly(2020, 6, 1), model.Anniversary);

        var dateTime = cut.FindComponents<FlareDateTimePicker>().Single(c => c.Instance.Label == "Created At");
        await cut.InvokeAsync(() => dateTime.Instance.ValueChanged.InvokeAsync(new DateTimeOffset(2020, 1, 2, 3, 4, 0, TimeSpan.Zero)));
        Assert.Equal(new DateTime(2020, 1, 2, 3, 4, 0), model.CreatedAt.DateTime);

        var updated = cut.FindComponents<FlareDateTimePicker>().Single(c => c.Instance.Label == "Updated At");
        await cut.InvokeAsync(() => updated.Instance.ValueChanged.InvokeAsync(new DateTimeOffset(2021, 2, 3, 4, 5, 0, TimeSpan.Zero)));
        Assert.Equal(new DateTime(2021, 2, 3, 4, 5, 0), model.UpdatedAt);

        var select = cut.FindComponent<FlareSelect<ContactKind>>();
        await cut.InvokeAsync(() => select.Instance.ValueChanged.InvokeAsync(ContactKind.Billing));
        Assert.Equal(ContactKind.Billing, model.Kind);

        var optional = cut.FindComponent<FlareSelect<ContactKind?>>();
        await cut.InvokeAsync(() => optional.Instance.ValueChanged.InvokeAsync(ContactKind.Sales));
        Assert.Equal(ContactKind.Sales, model.OptionalKind);
        await cut.InvokeAsync(() => optional.Instance.ValueChanged.InvokeAsync(null));
        Assert.Null(model.OptionalKind);

        var token = cut.FindComponent<FlareField<Guid>>();
        var id = Guid.NewGuid();
        await cut.InvokeAsync(() => token.Instance.ValueChanged.InvokeAsync(id));
        Assert.Equal(id, model.Token);

        var checkbox = cut.FindComponent<FlareCheckbox<bool>>();
        await cut.InvokeAsync(() => checkbox.Instance.ValueChanged.InvokeAsync(true));
        Assert.True(model.Active);

        var optionalCheckbox = cut.FindComponent<FlareCheckbox<bool?>>();
        await cut.InvokeAsync(() => optionalCheckbox.Instance.ValueChanged.InvokeAsync(true));
        Assert.True(model.Agreed);
    }

    [Fact]
    public void InvalidSubmitShowsFieldErrorAndSummaryLink()
    {
        var model = new Profile { Name = "", Age = 0 };
        var invalid = false;
        var cut = Render<FlareFormBuilder<Profile>>(p => p
            .Add(x => x.Model, model)
            .Add(x => x.OnInvalidSubmit, (EditContext _) => invalid = true));

        cut.Find("form").Submit();

        cut.WaitForAssertion(() =>
        {
            Assert.True(invalid);
            Assert.Contains("Name is required", cut.Markup);
            Assert.Contains("Age out of range", cut.Markup);
            Assert.Contains("Anniversary is required", cut.Markup);
        });

        var nameField = cut.FindComponent<FlareField<string>>();
        Assert.Contains("Name is required", nameField.Markup);
        var link = cut.FindAll($".{Css.Classes.Validation.SummaryLink}")
            .Single(a => a.TextContent.Contains("Name is required"));
        Assert.Equal(nameField.Find("input").Id, link.GetAttribute("href")!.TrimStart('#'));

        var dateField = cut.FindComponents<FlareDatePicker>().Single(c => c.Instance.Label == "Anniversary");
        var dateLink = cut.FindAll($".{Css.Classes.Validation.SummaryLink}")
            .Single(a => a.TextContent.Contains("Anniversary is required"));
        Assert.Equal(dateField.Find("input").Id, dateLink.GetAttribute("href")!.TrimStart('#'));
    }

    [Fact]
    public void ValidSubmitPassesTheModel()
    {
        var model = new Profile { Name = "Ada", Age = 36, Anniversary = new DateOnly(2020, 6, 1) };
        Profile? submitted = null;
        var cut = Render<FlareFormBuilder<Profile>>(p => p
            .Add(x => x.Model, model)
            .Add(x => x.OnValidSubmit, (Profile value) => submitted = value));

        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.Same(model, submitted));
    }

    [Fact]
    public void ResetReplacesTheModelAndClearsTheFields()
    {
        var model = new Profile { Name = "Ada", Age = 36, Active = true };
        Profile? bound = null;
        var cut = Render<FlareFormBuilder<Profile>>(p => p
            .Add(x => x.Model, model)
            .Add(x => x.ModelChanged, (Profile value) => bound = value));

        cut.Find("button[type=reset]").Click();

        cut.WaitForAssertion(() =>
        {
            Assert.NotNull(bound);
            Assert.NotSame(model, bound);
            Assert.Equal("", cut.FindComponent<FlareField<string>>().Instance.Value);
            Assert.Equal(0, cut.FindComponent<FlareNumericField<int>>().Instance.Value);
            Assert.False(bound!.Active);
        });
    }
}
