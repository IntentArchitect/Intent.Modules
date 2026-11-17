using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiTraitModel", Version = "1.0")]

namespace Intent.Modules.Modelers.UI.Api
{
    /// <summary>
    /// An element that can be the target of a Composition, i.e. placed inside a UI element or a Region.
    /// </summary>
    public interface IPlaceableModel : IElementWrapper, IMetadataModel
    {
    }
}