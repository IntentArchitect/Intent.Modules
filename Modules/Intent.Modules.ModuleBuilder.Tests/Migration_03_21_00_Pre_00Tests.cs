extern alias mb;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Intent.Persistence.V2;
using mb::Intent.ModuleBuilder.Api;
using mb::Intent.Modules.ModuleBuilder.Migrations;
using NSubstitute;
using Shouldly;
using Xunit;
using Ids = mb::Intent.Modules.ModuleBuilder.Migrations.Migration_03_21_00_Pre_00.Ids;

namespace Intent.Modules.ModuleBuilder.Tests;

public class Migration_03_21_00_Pre_00Tests
{
    /// <summary>
    /// The migration reads and writes these in consumers' metadata, so a typo silently leaves Anchor Points behind.
    /// They must equal this module's own Module Builder ids.
    /// </summary>
    [Fact]
    public void Ids_match_the_module_metadata()
    {
        Ids.SettingsDefinitionId.ShouldBe("96a4fa17-6283-4626-835e-a8f013d98b19");
        Ids.OriginalAnchorPointsId.ShouldBe("838dcc53-b73e-4381-a3d2-db0afaf230b2");
        Ids.AnchorPointsId.ShouldBe("a2f67b96-fbe6-48ce-ac40-0283412d5798");
        Ids.AnchorSegmentsId.ShouldBe("c5c75dd7-f419-4a03-8b78-e395ede92ddd");
    }

    /// <summary>
    /// 3.21.0 built the migration on the concrete persistable types this module only gets transitively, an older
    /// version than any client ships, so it failed with a MissingMethodException everywhere. The migrations must take
    /// only the Persistence SDK's interfaces, which the client implements.
    /// </summary>
    [Theory]
    [InlineData(typeof(Migration_03_21_00_Pre_00))]
    [InlineData(typeof(Migration_03_21_01_Pre_00))]
    public void Migrations_depend_only_on_the_persistence_sdk(Type migration)
    {
        migration.GetConstructors().Single().GetParameters().Select(x => x.ParameterType)
            .ShouldBe([typeof(IPersistenceLoader)]);
        migration.GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
            .SelectMany(x => x.GetParameters().Select(p => p.ParameterType).Append(x.ReturnType))
            .ShouldAllBe(x => x.Assembly.GetName().Name != "Intent.IArchitect.Agent.Persistence");
    }

    [Fact]
    public void Anchor_points_are_copied_into_segments_and_re_keyed_onto_the_current_property()
    {
        const string points = "return [{x: 0, y: 0}, {x: 10, y: 5}];";
        var element = NewVisualSettings(("Anchor Points", Ids.OriginalAnchorPointsId, points));

        Migration_03_21_00_Pre_00.TryConvertAnchorPoints(element).ShouldBeTrue();

        Value(element, Ids.OriginalAnchorPointsId).ShouldBeNull();
        Property(element, Ids.AnchorPointsId).ShouldSatisfyAllConditions(
            x => x.Name.ShouldBe("Anchor Points"),
            x => x.Value.ShouldBe(points));
        Property(element, Ids.AnchorSegmentsId).ShouldSatisfyAllConditions(
            x => x.Name.ShouldBe("Anchor Segments"),
            x => x.Value.ShouldBe("const points = (() => {\nreturn [{x: 0, y: 0}, {x: 10, y: 5}];\n})(); return points?.map(p => [p, p]);"));
    }

    [Fact]
    public void Other_properties_are_kept()
    {
        var element = NewVisualSettings(
            ("Anchor Points", Ids.OriginalAnchorPointsId, "return [];"),
            ("Auto-Resize Default", "43c4e468-1139-42b3-a064-fb49f679b72b", "true"));

        Migration_03_21_00_Pre_00.TryConvertAnchorPoints(element).ShouldBeTrue();

        Value(element, "43c4e468-1139-42b3-a064-fb49f679b72b").ShouldBe("true");
    }

    [Fact]
    public void A_trailing_line_comment_does_not_swallow_the_closing_brackets()
    {
        var element = NewVisualSettings(("Anchor Points", Ids.OriginalAnchorPointsId, "return [{x: 0, y: 0}]; // top centre"));

        Migration_03_21_00_Pre_00.TryConvertAnchorPoints(element).ShouldBeTrue();

        Value(element, Ids.AnchorSegmentsId).ShouldEndWith("\n})(); return points?.map(p => [p, p]);");
    }

    [Theory]
    [InlineData("const w = getDimensions().width; return [{x: w, y: 0}];")]
    [InlineData("let p = []; return p;")]
    [InlineData("var p = []; return p;")]
    [InlineData("if (true) { return []; } return [];")]
    [InlineData("function f() { return []; } return f();")]
    public void Every_accepted_body_start_is_converted(string body)
    {
        var element = NewVisualSettings(("Anchor Points", Ids.OriginalAnchorPointsId, body));

        Migration_03_21_00_Pre_00.TryConvertAnchorPoints(element).ShouldBeTrue();

        Value(element, Ids.AnchorSegmentsId).ShouldContain(body);
    }

    [Fact]
    public void A_body_that_never_returned_an_array_is_kept_but_not_copied_into_segments()
    {
        var element = NewVisualSettings(("Anchor Points", Ids.OriginalAnchorPointsId, "[{x: 0, y: 0}]"));

        Migration_03_21_00_Pre_00.TryConvertAnchorPoints(element).ShouldBeTrue();

        Value(element, Ids.AnchorPointsId).ShouldBe("[{x: 0, y: 0}]");
        Value(element, Ids.AnchorSegmentsId).ShouldBeNull();
    }

    [Fact]
    public void Existing_anchor_segments_are_kept()
    {
        var element = NewVisualSettings(
            ("Anchor Points", Ids.OriginalAnchorPointsId, "return [];"),
            ("Anchor Segments", Ids.AnchorSegmentsId, "return [[{x: 1, y: 1}, {x: 2, y: 1}]];"));

        Migration_03_21_00_Pre_00.TryConvertAnchorPoints(element).ShouldBeTrue();

        Value(element, Ids.AnchorPointsId).ShouldBe("return [];");
        Value(element, Ids.AnchorSegmentsId).ShouldBe("return [[{x: 1, y: 1}, {x: 2, y: 1}]];");
    }

    [Fact]
    public void An_empty_original_property_is_dropped_without_adding_anything()
    {
        var element = NewVisualSettings(("Anchor Points", Ids.OriginalAnchorPointsId, null));

        Migration_03_21_00_Pre_00.TryConvertAnchorPoints(element).ShouldBeTrue();

        element.Stereotypes.Single().Properties.ShouldBeEmpty();
    }

    [Fact]
    public void Nothing_changes_without_the_original_property()
    {
        Migration_03_21_00_Pre_00.TryConvertAnchorPoints(NewVisualSettings()).ShouldBeFalse();
        Migration_03_21_00_Pre_00.TryConvertAnchorPoints(NewVisualSettings(("Anchor Points", Ids.AnchorPointsId, "return [];"))).ShouldBeFalse();

        var withoutStereotypes = Substitute.For<IElementPersistable>();
        withoutStereotypes.Stereotypes.Returns(new FakeStereotypes());
        Migration_03_21_00_Pre_00.TryConvertAnchorPoints(withoutStereotypes).ShouldBeFalse();
    }

    /// <summary>
    /// The 3.21.1-pre.0 migration runs the same conversion over applications 3.21.0-pre.0 already converted, so a
    /// second run must leave them, and their packages, alone.
    /// </summary>
    [Fact]
    public void Only_packages_with_an_original_property_are_converted_and_saved_and_a_second_run_does_nothing()
    {
        var unconverted = NewVisualSettings(("Anchor Points", Ids.OriginalAnchorPointsId, "return [];"));
        var converted = NewVisualSettings(("Anchor Points", Ids.AnchorPointsId, "return [];"));
        var changedPackage = NewPackage(unconverted);
        var untouchedPackage = NewPackage(converted);
        var designer = Substitute.For<IApplicationDesignerPersistable>();
        designer.GetPackages(Arg.Any<bool>(), Arg.Any<bool>()).Returns([changedPackage, untouchedPackage]);
        var application = Substitute.For<IApplicationPersistable>();
        application.GetDesigners().Returns([designer]);

        Migration_03_21_00_Pre_00.ConvertAnchorPoints(application);
        Migration_03_21_00_Pre_00.ConvertAnchorPoints(application);

        changedPackage.Received(1).Save();
        untouchedPackage.DidNotReceive().Save();
        Value(unconverted, Ids.AnchorSegmentsId).ShouldNotBeNull();
    }

    private static IPackageModelPersistable NewPackage(params IElementPersistable[] visualSettings)
    {
        var package = Substitute.For<IPackageModelPersistable>();
        package.GetElementsOfType(ElementVisualSettingsModel.SpecializationTypeId).Returns(visualSettings);
        return package;
    }

    private static IElementPersistable NewVisualSettings(params (string Name, string Id, string Value)[] properties)
    {
        var settings = new FakeStereotype(Ids.SettingsDefinitionId, "Settings");
        foreach (var (name, id, value) in properties)
        {
            settings.Properties.Add(id, name, value);
        }

        var element = Substitute.For<IElementPersistable>();
        element.SpecializationTypeId.Returns(ElementVisualSettingsModel.SpecializationTypeId);
        element.Name.Returns("Some Visual");
        element.Stereotypes.Returns(new FakeStereotypes(settings));
        return element;
    }

    private static IStereotypePropertyPersistable Property(IElementPersistable element, string propertyId) =>
        element.Stereotypes.Single().Properties.SingleOrDefault(x => x.DefinitionId == propertyId);

    private static string Value(IElementPersistable element, string propertyId) => Property(element, propertyId)?.Value;

    /// <summary>The lookups the client's collections make, which find stereotypes and properties by definition id.</summary>
    private sealed class FakeStereotypes(params IStereotypePersistable[] stereotypes) : IStereotypePersistableCollection
    {
        private readonly List<IStereotypePersistable> _items = [.. stereotypes];

        public bool Exists(string id) => _items.Any(x => x.DefinitionId == id);

        public bool TryGet(string id, out IStereotypePersistable stereotype)
        {
            stereotype = _items.SingleOrDefault(x => x.DefinitionId == id);
            return stereotype != null;
        }

        public IStereotypePersistable Get(string id) => _items.Single(x => x.DefinitionId == id);

        public IStereotypePersistable Add(string definitionId, string name, string definitionPackageId, string definitionPackageName, Action<IStereotypePersistable> configure = null) =>
            throw new NotSupportedException("The migration never adds a stereotype.");

        public void Remove(IStereotypePersistable stereotype) => _items.Remove(stereotype);

        public void Remove(string id) => _items.RemoveAll(x => x.DefinitionId == id);

        public IEnumerator<IStereotypePersistable> GetEnumerator() => _items.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed class FakeStereotype(string definitionId, string name) : IStereotypePersistable
    {
        public string DefinitionId { get; set; } = definitionId;
        public string Name { get; set; } = name;
        public string Comment { get; set; }
        public bool AddedByDefault { get; set; }
        public string DefinitionPackageName { get; set; }
        public string DefinitionPackageId { get; set; }
        public IStereotypePropertyPersistableCollection Properties { get; } = new FakeProperties();
    }

    private sealed class FakeProperties : IStereotypePropertyPersistableCollection
    {
        private readonly List<IStereotypePropertyPersistable> _items = [];

        public bool Exists(string id) => _items.Any(x => x.DefinitionId == id);

        public bool TryGet(string id, out IStereotypePropertyPersistable property)
        {
            property = _items.SingleOrDefault(x => x.DefinitionId == id);
            return property != null;
        }

        public IStereotypePropertyPersistable Get(string id) => _items.Single(x => x.DefinitionId == id);

        public IStereotypePropertyPersistable Add(string id, string name, string value, Action<IStereotypePropertyPersistable> configure = null)
        {
            var property = new FakeProperty { DefinitionId = id, Name = name, Value = value, IsActive = true };
            configure?.Invoke(property);
            _items.Add(property);
            return property;
        }

        public IStereotypePropertyPersistable Update(string id, string name, Action<IStereotypePropertyPersistable> configure)
        {
            var property = Get(id);
            property.Name = name;
            configure?.Invoke(property);
            return property;
        }

        public void Remove(IStereotypePropertyPersistable property) => _items.Remove(property);

        public void Remove(string id) => _items.RemoveAll(x => x.DefinitionId == id);

        public IEnumerator<IStereotypePropertyPersistable> GetEnumerator() => _items.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed class FakeProperty : IStereotypePropertyPersistable
    {
        public string DefinitionId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public bool IsActive { get; set; }
    }
}
