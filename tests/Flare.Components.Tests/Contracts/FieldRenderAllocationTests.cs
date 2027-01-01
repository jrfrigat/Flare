using System.Linq.Expressions;
using Flare.Components.Combobox;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components.Tests;

/// <summary>
/// TASK-1402 regression tests: the validation wrapper renders once, declarative option parsing is
/// cached by frame identity, and row callbacks survive highlight re-renders.
/// </summary>
public class FieldRenderAllocationTests : FlareTestContext
{
    private sealed class PasswordModel
    {
        public string? Password { get; set; }
    }

    private sealed class ObservedPasswordField : FlarePasswordField
    {
        public int Rendered { get; private set; }

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            Rendered++;
            return base.OnAfterRenderAsync(firstRender);
        }
    }

    [Fact]
    public async Task PasswordField_ValidationChange_RendersOnlyTheInnerField()
    {
        var model = new PasswordModel();
        var context = new EditContext(model);
        var store = new ValidationMessageStore(context);
        var fieldId = new FieldIdentifier(model, nameof(PasswordModel.Password));

        var cut = Render<EditForm>(p => p
            .Add(x => x.EditContext, context)
            .Add(x => x.ChildContent, (RenderFragment<EditContext>)(_ => b =>
            {
                b.OpenComponent<ObservedPasswordField>(0);
                b.AddAttribute(1, nameof(FlarePasswordField.Value), model.Password);
                b.AddAttribute(2, nameof(FlarePasswordField.For),
                    (Expression<Func<string>>)(() => model.Password!));
                b.CloseComponent();
            })));

        var field = cut.FindComponent<ObservedPasswordField>();
        var renders = field.Instance.Rendered;

        await cut.InvokeAsync(() =>
        {
            store.Add(fieldId, "Password is too short");
            context.NotifyValidationStateChanged();
        });

        Assert.Equal("Password is too short", cut.Find($".{Css.Classes.Input.HelperError}").TextContent.Trim());
        Assert.Equal(renders, field.Instance.Rendered);
    }

    [Fact]
    public void PasswordField_RootCarriesThePasswordMarkerAndCallerClass()
    {
        var cut = Render<FlarePasswordField>(p => p.Add(x => x.Class, "custom-pass"));

        var root = cut.Find($".{Css.Classes.Input.Root}");
        Assert.Contains(Css.Classes.PasswordInput.Root, root.ClassList);
        Assert.Contains("custom-pass", root.ClassList);
    }

    private static RenderFragment OptionFragment(string[] labels)
    {
        return b =>
        {
            var seq = 0;
            for (var i = 0; i < labels.Length; i++)
            {
                b.OpenElement(seq++, "option");
                b.AddAttribute(seq++, "value", i);
                b.AddContent(seq++, labels[i]);
                b.CloseElement();
            }
        };
    }

    [Fact]
    public void DeclarativeOptionsCache_ReusesUnchangedFrames_AndReparsesChangedOnes()
    {
        var labels = new string[80];
        for (var i = 0; i < labels.Length; i++) labels[i] = "Option " + i;

        DeclaredOptions.DeclaredOptionsCache<string>? cache = null;
        var first = DeclaredOptions.ParseOrNullCached<string>(OptionFragment(labels), ref cache);
        var same = DeclaredOptions.ParseOrNullCached<string>(OptionFragment(labels), ref cache);

        Assert.NotNull(first);
        Assert.Same(first, same);
        Assert.Equal(labels.Length, first!.Values.Count);

        var changedLabels = (string[])labels.Clone();
        changedLabels[0] = "Changed";
        var changed = DeclaredOptions.ParseOrNullCached<string>(OptionFragment(changedLabels), ref cache);

        Assert.NotNull(changed);
        Assert.NotSame(first, changed);
        Assert.Equal("Changed", changed!.Labels["0"]);

        var cleared = DeclaredOptions.ParseOrNullCached<string>(null, ref cache);
        Assert.Null(cleared);
    }

    [Fact]
    public void DeclarativeOptionsCache_UnchangedRenderAllocatesLessThanAParse()
    {
        var labels = new string[120];
        for (var i = 0; i < labels.Length; i++) labels[i] = "Option " + i;

        DeclaredOptions.DeclaredOptionsCache<string>? cache = null;
        DeclaredOptions.ParseOrNullCached<string>(OptionFragment(labels), ref cache);

        var beforeReuse = GC.GetAllocatedBytesForCurrentThread();
        DeclaredOptions.ParseOrNullCached<string>(OptionFragment(labels), ref cache);
        var reusedBytes = GC.GetAllocatedBytesForCurrentThread() - beforeReuse;

        var changed = (string[])labels.Clone();
        changed[0] = "Changed";
        var beforeParse = GC.GetAllocatedBytesForCurrentThread();
        DeclaredOptions.ParseOrNullCached<string>(OptionFragment(changed), ref cache);
        var parsedBytes = GC.GetAllocatedBytesForCurrentThread() - beforeParse;

        Assert.True(reusedBytes * 2 < parsedBytes,
            $"Unchanged render allocated {reusedBytes} bytes against {parsedBytes} for a changed parse.");
    }

    [Fact]
    public void OptionList_ReusesRowHandlersAcrossRendersAndHighlightMoves()
    {
        var rows = new List<ComboboxRow<string>>
        {
            new(false, null, "Alpha", 0),
            new(false, null, "Beta", 1),
        };
        var selected = new List<string>();

        var select = EventCallback.Factory.Create<string>(this, v => selected.Add(v));
        var cut = Render<FlareOptionList<string>>(p => p
            .Add(x => x.Rows, rows)
            .Add(x => x.HighlightedIndex, 0)
            .Add(x => x.OnSelect, select));

        var first = cut.Instance.HandlersFor(rows[0]);
        cut.Render(p => p
            .Add(x => x.Rows, rows)
            .Add(x => x.HighlightedIndex, 1)
            .Add(x => x.OnSelect, select));
        var afterHighlight = cut.Instance.HandlersFor(rows[0]);

        Assert.Equal(first, afterHighlight);

        cut.FindAll($".{Css.Classes.Listbox.Option}")[0].Click();
        Assert.Equal(["Alpha"], selected);
    }
}
