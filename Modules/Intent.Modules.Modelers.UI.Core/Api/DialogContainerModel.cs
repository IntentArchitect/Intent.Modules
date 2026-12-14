using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiElementModel", Version = "1.0")]

namespace Intent.Modelers.UI.Core.Api
{
    [IntentManaged(Mode.Fully, Signature = Mode.Fully)]
    public class DialogContainerModel : IMetadataModel, IHasStereotypes, IHasName, IElementWrapper, IComponentModel
    {
        public const string SpecializationType = "Dialog Container";
        public const string SpecializationTypeId = "1260ae89-b0cc-4ae0-b21c-7e26d45f16a5";
        protected readonly IElement _element;

        [IntentManaged(Mode.Fully)]
        public DialogContainerModel(IElement element, string requiredType = SpecializationTypeId)
        {
            if (!requiredType.Equals(element.SpecializationType, StringComparison.InvariantCultureIgnoreCase) && !requiredType.Equals(element.SpecializationTypeId, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new Exception($"Cannot create a '{GetType().Name}' from element with specialization type '{element.SpecializationType}'. Must be of type '{SpecializationType}'");
            }
            _element = element;
        }

        public string Id => _element.Id;

        public string Name => _element.Name;

        public string Comment => _element.Comment;

        public IEnumerable<IStereotype> Stereotypes => _element.Stereotypes;

        public IElement InternalElement => _element;

        public DialogTitleModel TitleContainer => _element.ChildElements
            .GetElementsOfType(DialogTitleModel.SpecializationTypeId)
            .Select(x => new DialogTitleModel(x))
            .SingleOrDefault();

        public DialogContentModel ContentContainer => _element.ChildElements
            .GetElementsOfType(DialogContentModel.SpecializationTypeId)
            .Select(x => new DialogContentModel(x))
            .SingleOrDefault();

        public DialogActionsModel ActionsContainer => _element.ChildElements
            .GetElementsOfType(DialogActionsModel.SpecializationTypeId)
            .Select(x => new DialogActionsModel(x))
            .SingleOrDefault();

        public override string ToString()
        {
            return _element.ToString();
        }

        public bool Equals(DialogContainerModel other)
        {
            return Equals(_element, other?._element);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((DialogContainerModel)obj);
        }

        public override int GetHashCode()
        {
            return (_element != null ? _element.GetHashCode() : 0);
        }
    }

    [IntentManaged(Mode.Fully)]
    public static class DialogContainerModelExtensions
    {

        public static bool IsDialogContainerModel(this ICanBeReferencedType type)
        {
            return type != null && type is IElement element && element.SpecializationTypeId == DialogContainerModel.SpecializationTypeId;
        }

        public static DialogContainerModel AsDialogContainerModel(this ICanBeReferencedType type)
        {
            return type.IsDialogContainerModel() ? new DialogContainerModel((IElement)type) : null;
        }
    }
}