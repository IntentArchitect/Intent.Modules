using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiTraitModel", Version = "1.0")]

namespace Intent.Modules.Modelers.UI.Api
{
    /// <summary>
    /// An element that is implemented in its own source file and can carry the Implementation stereotype.
    /// </summary>
    public interface IImplementableModel : IElementWrapper, IMetadataModel
    {
    }
}