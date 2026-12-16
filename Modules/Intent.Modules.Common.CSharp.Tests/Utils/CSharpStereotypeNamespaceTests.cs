using Intent.Modules.Common.CSharp.Utils;
using Shouldly;
using Xunit;

namespace Intent.Modules.Common.CSharp.Tests.Utils;

public class CSharpStereotypeNamespaceTests
{
    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("   ", "")]
    [InlineData(";", "")]
    [InlineData("using ;", "")]
    [InlineData("My.Namespace", "My.Namespace")]
    [InlineData("  My.Namespace  ", "My.Namespace")]
    [InlineData("My.Namespace;", "My.Namespace")]
    [InlineData("My.Namespace ; ", "My.Namespace")]
    [InlineData("My.Namespace;;", "My.Namespace")]
    [InlineData("using My.Namespace;", "My.Namespace")]
    [InlineData("using   My.Namespace", "My.Namespace")]
    [InlineData("  using My.Namespace ;  ", "My.Namespace")]
    [InlineData("using\tMy.Namespace;", "My.Namespace")]
    // Names that merely start with "using" are legitimate namespaces.
    [InlineData("Usingly.Ns", "Usingly.Ns")]
    [InlineData("usingMy.Ns", "usingMy.Ns")]
    [InlineData("using.Ns", "using.Ns")]
    [InlineData("My.Using.Ns", "My.Using.Ns")]
    public void ItShouldNormalize(string? value, string expected)
    {
        CSharpStereotypeNamespace.Normalize(value).ShouldBe(expected);
    }
}
