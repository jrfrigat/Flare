using Flare.Abstractions;
using Flare.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Flare.Components.Tests;

public class OtpCellSelectionTests : FlareTestContext
{
    private readonly List<string> _values = [];
    private readonly SelectionStub _element = new();

    public OtpCellSelectionTests()
    {
        Services.AddSingleton<IElementJsService>(_element);
    }

    private IRenderedComponent<FlareOtpField> RenderOtp(string value = "123456", bool error = false)
        => Render<FlareOtpField>(p => p
            .Add(x => x.Value, value)
            .Add(x => x.Error, error)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string>(this, _values.Add)));

    private static string[] Cells(IRenderedComponent<FlareOtpField> cut)
        => cut.FindAll("input").Select(i => i.GetAttribute("value") ?? string.Empty).ToArray();

    [Fact]
    public void FocusingACellSelectsItsContent()
    {
        var cut = RenderOtp();

        cut.FindAll("input")[2].TriggerEvent("onfocus", new FocusEventArgs());

        Assert.Equal(1, _element.SelectCalls);
    }

    [Fact]
    public void ClickingAFilledCellSelectsItsContent()
    {
        var cut = RenderOtp();

        cut.FindAll("input")[1].Click();

        Assert.Equal(1, _element.SelectCalls);
    }

    [Fact]
    public void TypingAfterClickingAFilledCellReplacesTheDigit()
    {
        var cut = RenderOtp();

        var cell = cut.FindAll("input")[1];
        cell.Click();
        cell.Input("9");

        Assert.Equal(["1", "9", "3", "4", "5", "6"], Cells(cut));
        Assert.Equal("193456", _values[^1]);
    }

    [Fact]
    public void TypingAfterAnErrorReplacesTheDigit()
    {
        var cut = RenderOtp(value: "000000", error: true);

        var cell = cut.FindAll("input")[2];
        cell.Click();
        cell.Input("7");

        Assert.Equal(["0", "0", "7", "0", "0", "0"], Cells(cut));
        Assert.Equal("007000", _values[^1]);
    }

    private sealed class SelectionStub : IElementJsService
    {
        public int SelectCalls { get; private set; }

        public ValueTask FocusAndSelectAsync(ElementReference element) => ValueTask.CompletedTask;

        public ValueTask SelectAsync(ElementReference element)
        {
            SelectCalls++;
            return ValueTask.CompletedTask;
        }

        public ValueTask BlurAsync(ElementReference element) => ValueTask.CompletedTask;
        public ValueTask SelectRangeAsync(ElementReference element, int start, int end) => ValueTask.CompletedTask;
        public ValueTask<int[]?> GetSelectionAsync(ElementReference element) => ValueTask.FromResult<int[]?>(null);
        public ValueTask SetValueAndCaretAsync(ElementReference element, string value, int start, int end) => ValueTask.CompletedTask;
        public ValueTask<ElementBounds> GetBoundsAsync(ElementReference element) => ValueTask.FromResult(default(ElementBounds));
    }
}
