using Intent.Modelers.UI.Api;
using Intent.Modules.Modelers.UI.Migrations;
using Intent.Persistence.V2;
using NSubstitute;
using Shouldly;
using Xunit;
using Ids = Intent.Modules.Modelers.UI.Migrations.Migration_02_00_00_Pre_00.Ids;

namespace Intent.Modules.Modelers.UI.Tests.Migrations;

public class Migration_02_00_00_Pre_00Tests
{
    private const string LayoutHeaderTypeId = "a6c3a89e-5932-4ab6-a406-75444f05beee";
    private const string LayoutSiderTypeId = "c505f35f-7148-46a3-a812-d9f53a174490";
    private const string LayoutBodyTypeId = "11636699-8bad-4693-8c15-8141bd66d04f";
    private const string LayoutFooterTypeId = "5d4fe8e9-2ccf-42ea-af60-04c6970c9ecb";
    private const string LayoutProfileMenuTypeId = "2362db31-5a1f-4db1-b437-4b3b5a193ea4";

    /// <summary>
    /// The migration recognises an un-migrated layout region only by its 1.x element type id, and 2.0 no longer defines
    /// those types — so a typo here does not fail loudly, it leaves the element orphaned with no way back. These are the
    /// ids the named layout regions shipped under.
    /// </summary>
    [Fact]
    public void Legacy_layout_region_ids_match_the_1x_metadata()
    {
        Ids.LegacyLayoutRegionTypeIds.ShouldBe(
            [
            LayoutHeaderTypeId,
            LayoutSiderTypeId,
            LayoutBodyTypeId,
            LayoutFooterTypeId,
            LayoutProfileMenuTypeId
            ],
            ignoreOrder: true);
    }

    /// <summary>
    /// The name is what carries the meaning the element type used to hold: a Layout Header is named "Header", and a
    /// Region is by definition a user-named placement point. Renaming on conversion would lose that.
    /// </summary>
    [Theory]
    [InlineData(LayoutHeaderTypeId, "Header")]
    [InlineData(LayoutSiderTypeId, "Sider")]
    [InlineData(LayoutBodyTypeId, "Body")]
    [InlineData(LayoutFooterTypeId, "Footer")]
    [InlineData(LayoutProfileMenuTypeId, "ProfileMenu")]
    public void Retypes_a_named_layout_region_to_Region_keeping_its_name(string legacyTypeId, string name)
    {
        var element = NewElement(legacyTypeId, name);

        Migration_02_00_00_Pre_00.TryConvertLayoutRegion(element).ShouldBeTrue();

        element.SpecializationTypeId.ShouldBe(RegionModel.SpecializationTypeId);
        element.SpecializationType.ShouldBe(RegionModel.SpecializationType);
        element.Name.ShouldBe(name);
    }

    /// <summary>
    /// The sweep runs over every element in the package, so anything that is not one of the five must be left exactly
    /// as it is — including the Page and Dialog the same migration has just converted Components into.
    /// </summary>
    [Theory]
    [InlineData("Page")]
    [InlineData("Dialog")]
    [InlineData("Component")]
    [InlineData("Layout")]
    public void Leaves_every_other_element_type_alone(string specializationType)
    {
        var typeId = specializationType switch
        {
            "Page" => PageModel.SpecializationTypeId,
            "Dialog" => DialogModel.SpecializationTypeId,
            "Component" => ComponentModel.SpecializationTypeId,
            _ => LayoutModel.SpecializationTypeId
        };
        var element = NewElement(typeId, "Untouched");

        Migration_02_00_00_Pre_00.TryConvertLayoutRegion(element).ShouldBeFalse();

        element.SpecializationTypeId.ShouldBe(typeId);
        element.Name.ShouldBe("Untouched");
    }

    /// <summary>
    /// Running an already-migrated model through the sweep again must be a no-op rather than a second conversion, since
    /// a Region is not one of the legacy types.
    /// </summary>
    [Fact]
    public void Is_idempotent()
    {
        var element = NewElement(LayoutHeaderTypeId, "Header");

        Migration_02_00_00_Pre_00.TryConvertLayoutRegion(element).ShouldBeTrue();
        Migration_02_00_00_Pre_00.TryConvertLayoutRegion(element).ShouldBeFalse();

        element.SpecializationTypeId.ShouldBe(RegionModel.SpecializationTypeId);
    }

    private static IElementPersistable NewElement(string specializationTypeId, string name)
    {
        var element = Substitute.For<IElementPersistable>();
        element.Name.Returns(name);
        element.SpecializationTypeId = specializationTypeId;
        return element;
    }
}
