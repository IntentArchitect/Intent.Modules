using Intent.Metadata.Models;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiTraitModel", Version = "1.0")]

namespace Intent.Modules.Common
{
    /// <summary>
    /// Indicates that the model can be the type of a field, property or return on a data-transfer element (DTO, Command, Query, integration message).
    /// </summary>
    public interface IDataTransferTypeModel : IElementWrapper, IMetadataModel
    {
    }
}