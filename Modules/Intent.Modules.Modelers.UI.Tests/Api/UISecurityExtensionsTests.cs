using System.Collections.Generic;
using System.Linq;
using Intent.Exceptions;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Intent.Modules.Modelers.UI.Tests.Api;

/// <summary>
/// The effective-security rule mirrors Intent.Metadata.Security's SecurityModelHelpers: read the element, its folders
/// and its package outwards, collect every Secured, stop at the first Unsecured, and reject both on one level.
/// </summary>
public class UISecurityExtensionsTests
{
    private const string SecuredId = UIStereotypeExtensions.Secured.DefinitionId;
    private const string UnsecuredId = UIStereotypeExtensions.Unsecured.DefinitionId;

    [Fact]
    public void Nothing_applied_anywhere_is_unspecified()
    {
        var package = Package();
        var page = Element("Page", Folder("pages", package), package);

        var security = page.GetSecurity();

        security.IsUnspecified.ShouldBeTrue();
        security.IsSecured.ShouldBeFalse();
        security.IsUnsecured.ShouldBeFalse();
    }

    [Fact]
    public void Secured_on_the_element_is_secured_with_its_roles_and_policy()
    {
        var package = Package();
        var page = Element("Page", null, package, Secured(roles: "Admin, Customer ", policy: " CanBuy"));

        var security = page.GetSecurity();

        security.IsSecured.ShouldBeTrue();
        security.Requirements.Count.ShouldBe(1);
        security.Requirements[0].Roles.ShouldBe(new[] { "Admin", "Customer" });
        security.Requirements[0].Policy.ShouldBe("CanBuy");
        security.Requirements[0].AppliedTo.ShouldBeSameAs(page);
    }

    [Fact]
    public void Secured_on_the_package_secures_an_element_that_states_nothing()
    {
        var package = Package(Secured());
        var page = Element("Page", Folder("pages", package), package);

        var security = page.GetSecurity();

        security.IsSecured.ShouldBeTrue();
        security.Requirements.Single().IsAuthenticatedOnly.ShouldBeTrue();
        security.Requirements.Single().AppliedTo.ShouldBeSameAs(package);
    }

    [Fact]
    public void Secured_at_every_level_accumulates_innermost_first()
    {
        var package = Package(Secured(roles: "User"));
        var folder = Folder("admin", package, Secured(roles: "Admin"));
        var page = Element("Page", folder, package, Secured(policy: "Audit"), Secured(policy: "TwoFactor"));

        var security = page.GetSecurity();

        security.Requirements.Select(r => r.Policy ?? string.Join(",", r.Roles))
            .ShouldBe(new[] { "Audit", "TwoFactor", "Admin", "User" });
    }

    [Fact]
    public void Unsecured_on_the_element_inside_a_secured_package_is_unsecured()
    {
        var package = Package(Secured());
        var login = Element("Login", Folder("auth", package), package, Unsecured());

        var security = login.GetSecurity();

        security.IsUnsecured.ShouldBeTrue();
        security.Requirements.ShouldBeEmpty();
        security.UnsecuredAt.ShouldBeSameAs(login);
    }

    [Fact]
    public void Unsecured_folder_stops_the_walk_before_the_secured_package()
    {
        var package = Package(Secured());
        var folder = Folder("public", package, Unsecured());
        var page = Element("Landing", folder, package);

        var security = page.GetSecurity();

        security.IsUnsecured.ShouldBeTrue();
        security.UnsecuredAt.ShouldBeSameAs(folder);
    }

    [Fact]
    public void Secured_element_inside_an_unsecured_folder_keeps_only_its_own_requirement()
    {
        var package = Package(Secured(roles: "User"));
        var folder = Folder("public", package, Unsecured());
        var page = Element("Account", folder, package, Secured(roles: "Member"));

        var security = page.GetSecurity();

        security.IsSecured.ShouldBeTrue();
        security.IsUnsecured.ShouldBeFalse();
        security.Requirements.Single().Roles.ShouldBe(new[] { "Member" });
    }

    [Fact]
    public void Secured_and_Unsecured_on_one_element_throws_an_element_exception()
    {
        var package = Package();
        var page = Element("Page", null, package, Secured(), Unsecured());

        Should.Throw<ElementException>(() => page.GetSecurity());
    }

    [Fact]
    public void Package_security_can_be_read_directly()
    {
        Package(Unsecured()).GetSecurity().IsUnsecured.ShouldBeTrue();
        Package(Secured()).GetSecurity().IsSecured.ShouldBeTrue();
        Package().GetSecurity().IsUnspecified.ShouldBeTrue();
    }

    private static IPackage Package(params IStereotype[] stereotypes)
    {
        var package = Substitute.For<IPackage>();
        package.Name.Returns("eShop.FrontEnd");
        package.Id.Returns("package-id");
        package.Stereotypes.Returns(stereotypes);
        return package;
    }

    private static IElement Folder(string name, IPackage package, params IStereotype[] stereotypes)
    {
        return Element(name, null, package, stereotypes);
    }

    private static IElement Element(string name, IElement parent, IPackage package, params IStereotype[] stereotypes)
    {
        var element = Substitute.For<IElement>();
        element.Name.Returns(name);
        element.Id.Returns(name + "-id");
        element.ParentElement.Returns(parent);
        element.Package.Returns(package);
        element.Stereotypes.Returns(stereotypes);
        return element;
    }

    private static IStereotype Secured(string roles = null, string policy = null)
    {
        return Stereotype(SecuredId, "Secured", new Dictionary<string, string> { ["Roles"] = roles, ["Policy"] = policy });
    }

    private static IStereotype Unsecured()
    {
        return Stereotype(UnsecuredId, "Unsecured", new Dictionary<string, string>());
    }

    private static IStereotype Stereotype(string definitionId, string name, Dictionary<string, string> values)
    {
        var properties = values
            .Select(kv =>
            {
                var property = Substitute.For<IStereotypeProperty>();
                property.Key.Returns(kv.Key);
                property.Value.Returns(kv.Value);
                return property;
            })
            .ToArray();

        var stereotype = Substitute.For<IStereotype>();
        stereotype.DefinitionId.Returns(definitionId);
        stereotype.Name.Returns(name);
        stereotype.Properties.Returns(properties);
        stereotype.TryGetProperty(Arg.Any<string>(), out Arg.Any<IStereotypeProperty>())
            .Returns(call =>
            {
                var match = properties.FirstOrDefault(p => p.Key == (string)call[0]);
                call[1] = match;
                return match != null;
            });
        return stereotype;
    }
}
