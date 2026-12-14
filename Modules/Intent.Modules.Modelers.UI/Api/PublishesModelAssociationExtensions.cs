using System.Collections.Generic;
using System.Linq;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiAssociationModelExtensions", Version = "1.0")]

namespace Intent.Modelers.UI.Api
{
    public static class PublishesModelAssociationExtensions
    {
        [IntentManaged(Mode.Fully)]
        public static IList<PublishesTargetEndModel> Publishes(this IEventParticipantModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == PublishesModel.SpecializationType && x.IsTargetEnd())
                .Select(x => PublishesModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<PublishesSourceEndModel> PublishedBy(this AppEventModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == PublishesModel.SpecializationType && x.IsSourceEnd())
                .Select(x => PublishesModel.CreateFromEnd(x).SourceEnd)
                .ToList();
        }

    }
}