using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiTraitModel", Version = "1.0")]

namespace Intent.Modules.Modelers.UI.Api
{
    /// <summary>
    /// A visual UI element (Layout, Page, Dialog, Component, or a framework module's equivalent). Can be the source of Navigation, Composition and Show Dialog associations, and can carry the Secured stereotype.
    /// </summary>
    public interface IUIElementModel : IElementWrapper, IMetadataModel
    {
    }
}