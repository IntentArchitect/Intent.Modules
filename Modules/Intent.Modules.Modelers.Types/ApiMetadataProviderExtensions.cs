using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiMetadataProviderExtensions", Version = "1.0")]

namespace Intent.Modelers.Types.Api
{
    public static class ApiMetadataProviderExtensions
    {
        public static IList<InterfaceModel> GetInterfaceModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(InterfaceModel.SpecializationTypeId)
                .Select(x => new InterfaceModel(x))
                .ToList();
        }

    }
}