using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiTraitModel", Version = "1.0")]

namespace Intent.Modules.Modelers.UI.Api
{
    /// <summary>
    /// An element that can be the target of a Uses association (a Store, View Model, UI Service, Utility, Proxy, or a framework module's equivalent).
    /// </summary>
    public interface IUsableModel : IElementWrapper, IMetadataModel
    {
    }
}