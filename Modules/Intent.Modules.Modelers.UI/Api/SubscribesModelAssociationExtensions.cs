using System.Collections.Generic;
using System.Linq;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiAssociationModelExtensions", Version = "1.0")]

namespace Intent.Modelers.UI.Api
{
    public static class SubscribesModelAssociationExtensions
    {
        [IntentManaged(Mode.Fully)]
        public static IList<SubscribesTargetEndModel> Subscribes(this IEventParticipantModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == SubscribesModel.SpecializationType && x.IsTargetEnd())
                .Select(x => SubscribesModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<SubscribesSourceEndModel> SubscribedBy(this AppEventModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == SubscribesModel.SpecializationType && x.IsSourceEnd())
                .Select(x => SubscribesModel.CreateFromEnd(x).SourceEnd)
                .ToList();
        }

    }
}