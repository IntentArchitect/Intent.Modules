using System.Collections.Generic;
using System.Linq;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiAssociationModelExtensions", Version = "1.0")]

namespace Intent.Modelers.UI.Api
{
    public static class ShowDialogModelAssociationExtensions
    {
        [IntentManaged(Mode.Fully)]
        public static IList<ShowDialogTargetEndModel> ShowDialogTargets(this IUIElementModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ShowDialogModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ShowDialogModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ShowDialogTargetEndModel> ShowDialogTargets(this ComponentOperationModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ShowDialogModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ShowDialogModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ShowDialogTargetEndModel> ShowDialogTargets(this ViewModelModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ShowDialogModel.SpecializationType && x.IsTargetEnd())
                .Select(x => ShowDialogModel.CreateFromEnd(x).TargetEnd)
                .ToList();
        }

        [IntentManaged(Mode.Fully)]
        public static IList<ShowDialogSourceEndModel> ShowDialogSources(this DialogModel model)
        {
            return model.InternalElement.AssociatedElements
                .Where(x => x.Association.SpecializationType == ShowDialogModel.SpecializationType && x.IsSourceEnd())
                .Select(x => ShowDialogModel.CreateFromEnd(x).SourceEnd)
                .ToList();
        }

    }
}