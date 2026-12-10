using System.Collections.Generic;
using System.Linq;
using Intent.Modelers.Domain.Api;
using Intent.Modelers.Eventing.Api;
using Intent.Modelers.Services.Api;
using Intent.Modelers.Services.CQRS.Api;
using Intent.Modelers.UI.Api;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiAssociationModelExtensions", Version = "1.0")]

namespace Intent.Modelers.Types.Api
{
    public static class ImplementsModelAssociationExtensions
    {
        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsTargetEndModel> ImplementsTargets(this ClassModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ImplementsModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ImplementsModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsTargetEndModel> ImplementsTargets(this DataContractModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ImplementsModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ImplementsModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsTargetEndModel> ImplementsTargets(this InterfaceModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ImplementsModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ImplementsModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsTargetEndModel> ImplementsTargets(this DTOModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ImplementsModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ImplementsModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsTargetEndModel> ImplementsTargets(this CommandModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ImplementsModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ImplementsModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsTargetEndModel> ImplementsTargets(this QueryModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ImplementsModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ImplementsModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsTargetEndModel> ImplementsTargets(this ServiceModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ImplementsModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ImplementsModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsTargetEndModel> ImplementsTargets(this ComponentModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ImplementsModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ImplementsModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsTargetEndModel> ImplementsTargets(this ContractModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ImplementsModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ImplementsModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsTargetEndModel> ImplementsTargets(this MessageModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ImplementsModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ImplementsModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsTargetEndModel> ImplementsTargets(this EventingDTOModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ImplementsModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ImplementsModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsSourceEndModel> ImplementsSources(this InterfaceModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ImplementsModel.SpecializationType && x.IsSourceEnd())
                .Select(x => ImplementsModel.CreateFromEnd(x).SourceEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ImplementsEndModel> ImplementsEnds(this InterfaceModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.IsImplementsEndModel())
                .Select(ImplementsEndModel.Create)
                .ToList();
        }

    }
}