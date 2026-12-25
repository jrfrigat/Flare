using Flare.Components;

namespace Flare.ApiDocGen.Tests;

public sealed class BaseChainTests
{
    private static ComponentExtractor Extractor()
    {
        var docs = new XmlDocReader();
        docs.Load([Path.ChangeExtension(typeof(BaseChainTests).Assembly.Location, ".xml"),
            Path.ChangeExtension(typeof(FlareTypedColumn<,>).Assembly.Location, ".xml")]);
        return new(docs);
    }

    [Fact]
    public void GenericBaseKeepsItsTypeArgument()
    {
        var inherits = Extractor().Extract(typeof(FlareTypedColumn<,>)).Inherits;
        Assert.Contains("FlareColumnBase<TItem>", inherits);
        Assert.Equal(1, inherits.Count(x => x == "FlareColumnBase"));
        Assert.Contains("ComponentBase", inherits);
        Assert.Equal("object", inherits[^1]);
    }

    [Fact]
    public void ClosedGenericBaseUsesTheFriendlyTypeName()
    {
        var inherits = Extractor().Extract(typeof(FlareTextField)).Inherits;
        Assert.Contains("FlareField<string>", inherits);
    }
}
