using System.Collections.Generic;
using System.Linq;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiAssociationModelExtensions", Version = "1.0")]

namespace Intent.Modelers.UI.Api
{
    public static class UsesModelAssociationExtensions
    {
        [IntentManaged(Mode.Fully)]
        public static IList<UsesTargetEndModel> Uses(this IDependentModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == UsesModel.SpecializationType && x.IsTargetEnd())
                .Select(x => UsesModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<UsesSourceEndModel> UsedBy(this IUsableModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == UsesModel.SpecializationType && x.IsSourceEnd())
                .Select(x => UsesModel.CreateFromEnd(x).SourceEnd)
                .ToList();
        }

    }
}