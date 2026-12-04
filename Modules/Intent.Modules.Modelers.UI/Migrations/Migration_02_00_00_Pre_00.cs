using System.Linq;
using Intent.Modelers.UI.Api;
using Intent.Persistence.V2;
using Intent.Plugins;
using Intent.RoslynWeaver.Attributes;
using Intent.Utils;

[assembly: DefaultIntentManaged(Mode.Merge)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Migrations.OnVersionMigration", Version = "1.0")]

namespace Intent.Modules.Modelers.UI.Migrations
{
    /// <summary>
    /// Converts 1.x screens onto the 2.0 element types. A Component carrying the <c>Page</c> stereotype becomes a Page,
    /// and one carrying the <c>Dialog</c> stereotype becomes a Dialog. Each keeps its id, so Navigation, Show Dialog,
    /// diagrams and anything else that points at it still resolve. The <c>Composable</c> stereotype, which 2.0 no longer
    /// defines, is removed from every element.
    /// <para>
    /// The named library layout regions (Layout Header, Sider, Body, Footer and Profile Menu) were deleted in 2.0 in
    /// favour of the generic <c>Region</c> — a user-named placement point. Each is retyped to Region, keeping its name
    /// and id, so "Header" stays "Header" and the Compositions and View Bindings pointing at it still resolve.
    /// </para>
    /// </summary>
    public class Migration_02_00_00_Pre_00 : IModuleMigration
    {
        private readonly IPersistenceLoader _persistenceLoader;

        public Migration_02_00_00_Pre_00(IPersistenceLoader persistenceLoader)
        {
            _persistenceLoader = persistenceLoader;
        }

        [IntentFully]
        public string ModuleId => "Intent.Modelers.UI";
        [IntentFully]
        public string ModuleVersion => "2.0.0-pre.0";

        public void Up()
        {
            // TryGetDesigner throws when the application has no User Interface designer (a Module Builder application
            // that installs this module for its API only), which failed the update, so look it up instead.
            var designer = _persistenceLoader.LoadCurrentApplication().GetDesigners()
                .SingleOrDefault(x => x.Id == ApiMetadataDesignerExtensions.UserInterfaceDesignerId);
            if (designer == null)
            {
                return;
            }

            foreach (var package in designer.GetPackages(false, false))
            {
                var changed = false;
                foreach (var element in package.GetElementsOfType(ComponentModel.SpecializationTypeId).ToList())
                {
                    changed |= TryConvertComponent(element);
                }

                // Retyping changes the very field the predicate matches on, so the matches are taken before mutating.
                foreach (var element in package.FindChildElements(x => Ids.LegacyLayoutRegionTypeIds.Contains(x.SpecializationTypeId)).ToList())
                {
                    changed |= TryConvertLayoutRegion(element);
                }

                foreach (var element in package.FindChildElements(x => x.Stereotypes?.Exists(Ids.ComposableStereotypeId) == true))
                {
                    element.Stereotypes.Remove(Ids.ComposableStereotypeId);
                    changed = true;
                }

                if (changed)
                {
                    package.Save();
                }
            }
        }

        // The Components' original type and stereotypes are not kept, so there is nothing to undo.
        public void Down()
        {
        }

        /// <summary>
        /// Retypes a Component with the Page stereotype to Page, keeping the stereotype since 2.0 defines it on Page with
        /// the same id. Otherwise retypes one with the Dialog stereotype to Dialog and removes that stereotype, which 2.0
        /// no longer defines. A Component carrying both becomes a Page: its Route makes it a screen in its own right.
        /// </summary>
        internal static bool TryConvertComponent(IElementPersistable element)
        {
            if (element.Stereotypes == null)
            {
                return false;
            }

            if (element.Stereotypes.Exists(Ids.PageStereotypeId))
            {
                element.SpecializationType = PageModel.SpecializationType;
                element.SpecializationTypeId = PageModel.SpecializationTypeId;
                if (element.Stereotypes.Exists(Ids.DialogStereotypeId))
                {
                    Logging.Log?.Warning($"Component '{element.Name}' had both the Page and Dialog stereotypes. It was converted to a Page.");
                    element.Stereotypes.Remove(Ids.DialogStereotypeId);
                }

                return true;
            }

            if (element.Stereotypes.Exists(Ids.DialogStereotypeId))
            {
                element.SpecializationType = DialogModel.SpecializationType;
                element.SpecializationTypeId = DialogModel.SpecializationTypeId;
                element.Stereotypes.Remove(Ids.DialogStereotypeId);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Retypes one of the 1.x named layout regions to the generic Region. The name is deliberately left alone: it
        /// already carries the meaning the element type used to (a Layout Header is named "Header"), which is exactly
        /// what a Region is — a user-named placement point.
        /// </summary>
        internal static bool TryConvertLayoutRegion(IElementPersistable element)
        {
            if (!Ids.LegacyLayoutRegionTypeIds.Contains(element.SpecializationTypeId))
            {
                return false;
            }

            element.SpecializationType = RegionModel.SpecializationType;
            element.SpecializationTypeId = RegionModel.SpecializationTypeId;
            return true;
        }

        /// <summary>
        /// Stereotype ids from Modelers.UI 1.x. Page is still defined in 2.0; Dialog and Composable are not, so they have
        /// no generated accessor.
        /// </summary>
        internal static class Ids
        {
            public const string PageStereotypeId = PageModelStereotypeExtensions.Page.DefinitionId;
            public const string DialogStereotypeId = "1f4165ee-41a0-4520-a193-9ae4d3413d1f";
            public const string ComposableStereotypeId = "5a2ba6fc-8512-4801-8b14-9d532c9c2616";

            /// <summary>
            /// Element type ids of the 1.x named layout regions. 2.0 deleted all five in favour of Region, so none has a
            /// generated accessor here; the ids are the only way left to recognise them in an un-migrated model.
            /// </summary>
            public static readonly string[] LegacyLayoutRegionTypeIds =
            [
                "a6c3a89e-5932-4ab6-a406-75444f05beee", // Layout Header
                "c505f35f-7148-46a3-a812-d9f53a174490", // Layout Sider
                "11636699-8bad-4693-8c15-8141bd66d04f", // Layout Body
                "5d4fe8e9-2ccf-42ea-af60-04c6970c9ecb", // Layout Footer
                "2362db31-5a1f-4db1-b437-4b3b5a193ea4"  // Layout Profile Menu
            ];
        }
    }
}
