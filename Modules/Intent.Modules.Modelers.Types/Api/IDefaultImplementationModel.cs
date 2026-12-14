using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiTraitModel", Version = "1.0")]

namespace Intent.Modules.Modelers.Types.Api
{
    /// <summary>
    /// Marks an interface member that has a body in the interface itself (a default implementation). The member sync does not copy it to implementers, and implementers are not required to declare it. Language modules decide how to emit the body; Intent.Types.Net emits a C# default interface member whose body the developer owns.
    /// </summary>
    public interface IDefaultImplementationModel : IElementWrapper, IMetadataModel
    {
    }
}