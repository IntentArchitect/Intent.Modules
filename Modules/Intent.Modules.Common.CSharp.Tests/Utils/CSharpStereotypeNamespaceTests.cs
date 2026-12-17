using System;
using System.Collections.Generic;
using Intent.Metadata.Models;
using Intent.Modules.Common.CSharp.Utils;
using NSubstitute;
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

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("My.Namespace")]
    [InlineData("  My.Namespace  ")]
    [InlineData("global::My.Namespace")]
    [InlineData("@class.Types")]
    [InlineData("My_Company.Types2")]
    [InlineData("Ünïcødé.Types")]
    public void ItShouldNotWarnForValidOrBlankNamespaces(string? value)
    {
        CSharpStereotypeNamespace.GetWarning(value, CSharpStereotypeNamespace.Normalize(value), "Type-Definition 'Money'")
            .ShouldBeNull();
    }

    [Theory]
    [InlineData("My.Namespace;", "My.Namespace")]
    [InlineData("using My.Namespace;", "My.Namespace")]
    [InlineData("using My.Namespace", "My.Namespace")]
    public void ItShouldWarnWhenTheNamespaceNeededCleaningUp(string value, string normalized)
    {
        var warning = CSharpStereotypeNamespace.GetWarning(value, CSharpStereotypeNamespace.Normalize(value), "Type-Definition 'Money'");

        warning.ShouldNotBeNull();
        warning.ShouldContain("Type-Definition 'Money'");
        warning.ShouldContain($"\"{value}\"");
        warning.ShouldContain($"Intent Architect is using \"{normalized}\" for now");
    }

    [Theory]
    [InlineData(";")]
    [InlineData("using ;")]
    public void ItShouldWarnWhenNothingButPunctuationIsLeft(string value)
    {
        var warning = CSharpStereotypeNamespace.GetWarning(value, CSharpStereotypeNamespace.Normalize(value), "Type-Definition 'Money'");

        warning.ShouldNotBeNull();
        warning.ShouldContain("holds no namespace");
    }

    [Theory]
    [InlineData("My Namespace")]
    [InlineData("My-Company.Types")]
    [InlineData("My..Types")]
    [InlineData(".My.Types")]
    [InlineData("My.Types.")]
    [InlineData("1Company.Types")]
    [InlineData("My.Types;Other")]
    [InlineData("using My Types;")]
    public void ItShouldWarnWhenTheNamespaceIsInvalid(string value)
    {
        var warning = CSharpStereotypeNamespace.GetWarning(value, CSharpStereotypeNamespace.Normalize(value), "Type-Definition 'Money'");

        warning.ShouldNotBeNull();
        warning.ShouldContain("not a valid C# namespace");
    }

    [Fact]
    public void ItShouldWarnOncePerElementUntilReset()
    {
        var element = Substitute.For<IElement>();
        element.Id.Returns(Guid.NewGuid().ToString());
        element.Name.Returns("Money");
        element.SpecializationType.Returns("Type-Definition");
        var package = Substitute.For<IPackage>();
        package.Name.Returns("Domain Types");
        element.Package.Returns(package);
        var warnings = new List<string>();

        CSharpStereotypeNamespace.NormalizeAndWarn("My.Types;", element, warnings.Add).ShouldBe("My.Types");
        CSharpStereotypeNamespace.NormalizeAndWarn("My.Types;", element, warnings.Add).ShouldBe("My.Types");

        warnings.ShouldHaveSingleItem().ShouldStartWith("The C# stereotype on Type-Definition 'Money' (package 'Domain Types')");

        CSharpStereotypeNamespace.ResetWarnings();
        CSharpStereotypeNamespace.NormalizeAndWarn("My.Types;", element, warnings.Add);

        warnings.Count.ShouldBe(2);
    }

    [Fact]
    public void ItShouldNotWarnForAValidNamespace()
    {
        var element = Substitute.For<IElement>();
        element.Id.Returns(Guid.NewGuid().ToString());
        var warnings = new List<string>();

        CSharpStereotypeNamespace.NormalizeAndWarn("My.Types", element, warnings.Add).ShouldBe("My.Types");

        warnings.ShouldBeEmpty();
    }
}
