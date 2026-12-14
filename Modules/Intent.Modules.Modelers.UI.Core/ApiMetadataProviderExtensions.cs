using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiMetadataProviderExtensions", Version = "1.0")]

namespace Intent.Modelers.UI.Core.Api
{
    public static class ApiMetadataProviderExtensions
    {
        public static IList<ComponentViewModel> GetComponentViewModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(ComponentViewModel.SpecializationTypeId)
                .Select(x => new ComponentViewModel(x))
                .ToList();
        }

    }
}